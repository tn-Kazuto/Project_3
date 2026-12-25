# Hướng dẫn Deploy lên Azure & Kích hoạt CI/CD

Tài liệu này tóm tắt các bước kích hoạt **GitHub Actions CI/CD** và triển khai **James Thew Culinary Platform** lên **Azure** (VM + Docker Compose hoặc Azure Container Registry).

---

## 1. Những gì đã được chuẩn bị sẵn trong Repo

### CI/CD (`.github/workflows/`)
- `frontend-ci.yml`: Tự động cài dependencies (`npm ci`), build production và chạy Vitest mỗi khi push/PR vào `main`, `master`, `develop`.
- `backend-ci.yml`: Tự động `dotnet restore`, `dotnet build --configuration Release` cho `JamesThew.slnx` và chạy bộ test `notification.tests` + `backend.tests`.
- `azure-cd.yml`: Pipeline CD hỗ trợ 2 chế độ:
  - `vm-compose`: SSH vào Azure Linux VM, kéo code mới, validate & rebuild `docker-compose.yml`, sau đó tự kiểm tra healthcheck `http://127.0.0.1:8000/health`.
  - `acr-build`: Đăng nhập Azure bằng OIDC (Federated Credentials, không dùng mật khẩu tĩnh), build & push toàn bộ 10 Docker image lên Azure Container Registry (ACR).
  - *An toàn mặc định:* Push lên `main` chỉ tự chạy deploy khi bạn bật biến repository `AZURE_DEPLOY_ENABLED=true`. Bạn cũng có thể chạy tay qua tab **Actions → Azure Continuous Deployment (CD) → Run workflow**.

### Bảo mật Web & Hạ tầng
- **Nginx (`frontend/nginx.conf`):**
  - Ẩn phiên bản Nginx (`server_tokens off`), chặn truy cập file ẩn (`/.env`, `/.git`).
  - Thêm bộ security headers: `Content-Security-Policy`, `X-Frame-Options: SAMEORIGIN`, `X-Content-Type-Options: nosniff`, `Referrer-Policy`, `Permissions-Policy`, `Cross-Origin-Opener-Policy`.
  - Rate limit tầng proxy `25r/s` (burst `50`) cho `/api/`, ẩn header `X-Powered-By` / `Server`.
  - Hỗ trợ upload video/tài liệu cuộc thi lên tới `60M`.
- **Supply Chain (`frontend/Dockerfile`):** Chuyển từ `npm install` sang `npm ci --no-audit --no-fund`.
- **API Gateway (`gateway/Program.cs`):**
  - Tắt header `Server` của Kestrel (`AddServerHeader = false`).
  - Built-in Rate Limiter theo IP: **20 req/phút** cho `/api/auth/login` & `/api/auth/register` (chống brute-force), **240 req/phút** cho API chung (bỏ qua `/health` và SignalR `/hub/`).
  - Bật `UseHsts()` ngoài môi trường Development, `UseForwardedHeaders()` giữ đúng IP thật & scheme HTTPS sau reverse proxy.
- **Identity Backend (`backend/Program.cs`):** Tắt `Server` header và bổ sung `X-Content-Type-Options`, `Referrer-Policy`.
- **Docker Compose (`docker-compose.yml`):**
  - Thêm volume bền vững `backend_uploads:/app/wwwroot/uploads` để không mất ảnh/video/PDF người dùng đã upload khi deploy lại.
  - Hỗ trợ truyền `FIREBASE_CREDENTIALS_JSON` qua biến môi trường bí mật (không bắt buộc mount file `./secrets` trên cloud).
  - Thêm `security_opt: no-new-privileges:true` cho `gateway`, `frontend`, `backend`.
- **Git hygiene (`.gitignore`):** Đã chặn commit `secrets/`, `backend/wwwroot/uploads/`, `uploads/`, `*.bak` và mọi file `.env`.

---

## 2. Triển khai trên Azure Linux VM + Docker Compose (Khuyên dùng)

### Bước 1: Tạo VM & mở tường lửa
- Tạo **Ubuntu 22.04/24.04 LTS**, khuyến nghị tối thiểu **2 vCPU / 8 GB RAM**.
- Trong **Networking (NSG)** chỉ mở inbound: `22` (SSH — nên giới hạn IP), `80` (HTTP), `443` (HTTPS). **Không mở** `1433`, `6379`, `5672`, `15672` ra Internet.

### Bước 2: Cài Docker & clone code vào `/opt/jamesthew`
```bash
curl -fsSL https://get.docker.com | sh
sudo usermod -aG docker $USER
sudo mkdir -p /opt/jamesthew && sudo chown $USER:$USER /opt/jamesthew
cd /opt/jamesthew
git clone <REPO_URL> .
```

### Bước 3: Tạo `.env` và cấu hình secrets trên VM
```bash
cp .env.example .env
nano .env
```
- Điền các giá trị mạnh cho: `SQL_PASSWORD`, `JWT_KEY` (≥ 32 ký tự), `ADMIN_SEED_PASSWORD` (16–72 ký tự), `BILLING_SERVICE_KEY`, `RABBITMQ_USER`, `RABBITMQ_PASS`, `REDIS_PASSWORD`.
- Đặt `FRONTEND_ORIGIN=https://<DOMAIN_CUA_BAN>` (bắt buộc đúng cả `https://` để CORS và SignalR hoạt động).
- Với Firebase: dùng `scp` đẩy `firebase-service-account.json` vào `/opt/jamesthew/secrets/firebase-service-account.json` (hoặc điền thẳng nội dung JSON vào `FIREBASE_CREDENTIALS_JSON`).
- Khởi chạy lần đầu (chỉ dùng `docker-compose.yml`, **không** dùng `docker-compose.override.yml`):
```bash
docker compose -f docker-compose.yml up -d --build
docker compose -f docker-compose.yml ps
```

### Bước 4: Bật HTTPS (bắt buộc cho Firebase Web Push & cookie `Secure`)
Cài **Caddy** làm reverse proxy tự cấp chứng chỉ Let's Encrypt:
```caddyfile
your-domain.com {
    reverse_proxy 127.0.0.1:3000
    header Strict-Transport-Security "max-age=31536000; includeSubDomains"
}
```

### Bước 5: Cấu hình GitHub Secrets & Variables để tự động CD
Vào **GitHub Repo → Settings → Secrets and variables → Actions**:

**Secrets (`vm-compose`):**
- `AZURE_VM_HOST`: IP public hoặc domain của VM.
- `AZURE_VM_USER`: tài khoản SSH (vd: `azureuser`).
- `AZURE_VM_SSH_KEY`: private key SSH (tạo cặp key riêng cho CI/CD).
- `AZURE_VM_SSH_PORT`: (tùy chọn, mặc định `22`).

**Variables (`vm-compose`):**
- `AZURE_DEPLOY_ENABLED`: `true`
- `AZURE_DEPLOY_TARGET`: `vm-compose`
- `AZURE_VM_APP_DIR`: `/opt/jamesthew`

*(Nếu dùng chế độ **`acr-build`** để push 10 image lên Azure Container Registry: đặt `AZURE_DEPLOY_TARGET=acr-build`, thêm Variable `AZURE_ACR_NAME` và 3 Secrets OIDC `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`.)*

---

## 3. Checklist bảo mật & vận hành trước khi go-live
- [ ] Đã đổi toàn bộ mật khẩu mặc định và `JWT_KEY` so với môi trường dev.
- [ ] Đã chạy backup định kỳ cả SQL Server volume (`jamesthew-sqlserver-data`) và uploads volume (`jamesthew-backend-uploads`).
- [ ] Chạy thử HTTPS và kiểm tra `GET https://<domain>/api/health` hoặc `/health` trả `200`, header `Server` bị ẩn, truy cập `https://<domain>/.env` trả `404`.
- [ ] Kiểm tra đăng nhập & đăng ký Firebase Web Push trên trình duyệt thật qua `https://`.
