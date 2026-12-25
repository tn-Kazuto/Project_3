# NFR-SEC — Bảo mật hệ thống (OWASP Top 10, STRIDE, SRS-03, JWT/Gateway Propagation, IDOR, PCI-DSS & SafeUrl)

- **Service / Miền kiểm thử:** `13-nfr` — Kiểm thử Phi Chức Năng Toàn Hệ Thống (Security · Performance · Resilience · Accessibility · Compatibility)
- **Thành phần & Công cụ liên quan:** `GatewayTokenPropagationMiddleware`, `GlobalExceptionMiddleware`, `JwtKeyValidator`, `[Authorize(Roles)]`, `CatalogEntitlementService`, `SafeUrlAttribute`, `SafeInternalPathAttribute`, `safeUrl.js`, `recipeVideo.js`, `CloudinaryUploadProvider`, `docker-compose.yml`
- **Đặc tả SRS & Mã nguồn đối chiếu:** `srsdetails/files/03-srs-security.md`, `gateway/Middlewares/GatewayTokenPropagationMiddleware.cs`, `backend/Middlewares/GlobalExceptionMiddleware.cs`, `backend/Validation/*.cs`, `frontend/src/utils/safeUrl.js`
- **Fixture & Cấu hình chuẩn:** Vector sentinel tổng hợp an toàn: giả mạo JWT `alg:none`/tampered claims, chèn lậu header `X-User-Id`/`X-User-Role`, IDOR chéo tài khoản, SQLi/XSS/Path Traversal/Open Redirect, quét PAN/CVV/PII trên SQL + Outbox + Logs.
- **Tổng số test case:** **140** (`Critical`: 114 · `Major`: 26 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường chuẩn hóa.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NFR-SEC-0001` | Auth & Crypto [qua YARP Gateway (:8000)] — SEC-AUTH-01: Mật khẩu người dùng trong `JamesThewDb.Users` luôn băm bằng BCrypt có salt riêng (`$2a$`/`$2b$`), không lưu plaintext [NFR-SEC-0001] | Critical | Untested |
| 2 | `NFR-SEC-0002` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — SEC-AUTH-01: Mật khẩu người dùng trong `JamesThewDb.Users` luôn băm bằng BCrypt có salt riêng (`$2a$`/`$2b$`), không lưu plaintext [NFR-SEC-0002] | Critical | Untested |
| 3 | `NFR-SEC-0003` | Auth & Crypto [qua YARP Gateway (:8000)] — SEC-AUTH-02: `JwtKeyValidator` chặn khởi động toàn bộ service nếu `Jwt:Key` < 32 UTF-8 bytes (256-bit) hoặc toàn khoảng trắng [NFR-SEC-0003] | Critical | Untested |
| 4 | `NFR-SEC-0004` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — SEC-AUTH-02: `JwtKeyValidator` chặn khởi động toàn bộ service nếu `Jwt:Key` < 32 UTF-8 bytes (256-bit) hoặc toàn khoảng trắng [NFR-SEC-0004] | Critical | Untested |
| 5 | `NFR-SEC-0005` | Auth & Crypto [qua YARP Gateway (:8000)] — JWT Algorithm Confusion (`alg: none` & `alg: HS384/RS256` giả mạo) bị từ chối `401` tại Gateway và cả 8 microservice [NFR-SEC-0005] | Critical | Untested |
| 6 | `NFR-SEC-0006` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT Algorithm Confusion (`alg: none` & `alg: HS384/RS256` giả mạo) bị từ chối `401` tại Gateway và cả 8 microservice [NFR-SEC-0006] | Critical | Untested |
| 7 | `NFR-SEC-0007` | Auth & Crypto [qua YARP Gateway (:8000)] — JWT Role Claim Tampering: Sửa payload `role: 'MEMBER'` thành `role: 'ADMIN'` mà không có khóa bí mật `JWT_KEY` [NFR-SEC-0007] | Critical | Untested |
| 8 | `NFR-SEC-0008` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT Role Claim Tampering: Sửa payload `role: 'MEMBER'` thành `role: 'ADMIN'` mà không có khóa bí mật `JWT_KEY` [NFR-SEC-0008] | Critical | Untested |
| 9 | `NFR-SEC-0009` | Auth & Crypto [qua YARP Gateway (:8000)] — JWT Issuer / Audience Mismatch (`iss != JamesThewApi` hoặc `aud != JamesThewClient`) bị từ chối dù ký đúng khóa [NFR-SEC-0009] | Critical | Untested |
| 10 | `NFR-SEC-0010` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT Issuer / Audience Mismatch (`iss != JamesThewApi` hoặc `aud != JamesThewClient`) bị từ chối dù ký đúng khóa [NFR-SEC-0010] | Critical | Untested |
| 11 | `NFR-SEC-0011` | Auth & Crypto [qua YARP Gateway (:8000)] — JWT hết hạn chính xác từng giây với `ClockSkew = TimeSpan.Zero` trên `GatewayTokenPropagationMiddleware` [NFR-SEC-0011] | Major | Untested |
| 12 | `NFR-SEC-0012` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT hết hạn chính xác từng giây với `ClockSkew = TimeSpan.Zero` trên `GatewayTokenPropagationMiddleware` [NFR-SEC-0012] | Major | Untested |
| 13 | `NFR-SEC-0013` | Auth & Crypto [qua YARP Gateway (:8000)] — Chống giả mạo header `X-User-Role: ADMIN` và `X-Subscription-Active: true` từ client bên ngoài gửi vào Gateway [NFR-SEC-0013] | Critical | Untested |
| 14 | `NFR-SEC-0014` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Chống giả mạo header `X-User-Role: ADMIN` và `X-Subscription-Active: true` từ client bên ngoài gửi vào Gateway [NFR-SEC-0014] | Critical | Untested |
| 15 | `NFR-SEC-0015` | Auth & Crypto [qua YARP Gateway (:8000)] — Kiểm toán Bảo mật Senior QA: Client bên ngoài chèn lậu `X-User-Id: 1` và `X-User-Email: admin@jamesthew.com` khi KHÔNG gửi JWT! [NFR-SEC-0015] | Critical | Untested |
| 16 | `NFR-SEC-0016` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Kiểm toán Bảo mật Senior QA: Client bên ngoài chèn lậu `X-User-Id: 1` và `X-User-Email: admin@jamesthew.com` khi KHÔNG gửi JWT! [NFR-SEC-0016] | Critical | Untested |
| 17 | `NFR-SEC-0017` | Auth & Crypto [qua YARP Gateway (:8000)] — Chống chèn lậu `X-User-Id` của người khác khi đang gửi kèm JWT hợp lệ của Member A (`UserId=105` nhưng gắn header `X-User-Id: 1`) [NFR-SEC-0017] | Critical | Untested |
| 18 | `NFR-SEC-0018` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Chống chèn lậu `X-User-Id` của người khác khi đang gửi kèm JWT hợp lệ của Member A (`UserId=105` nhưng gắn header `X-User-Id: 1`) [NFR-SEC-0018] | Critical | Untested |
| 19 | `NFR-SEC-0019` | Auth & Crypto [qua YARP Gateway (:8000)] — Bảo vệ khóa nội bộ `X-Service-Key` giữa Identity <-> Billing <-> Payment: từ chối `401/403` khi thiếu hoặc sai khóa [NFR-SEC-0019] | Critical | Untested |
| 20 | `NFR-SEC-0020` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Bảo vệ khóa nội bộ `X-Service-Key` giữa Identity <-> Billing <-> Payment: từ chối `401/403` khi thiếu hoặc sai khóa [NFR-SEC-0020] | Critical | Untested |
| 21 | `NFR-SEC-0021` | Auth & Crypto [qua YARP Gateway (:8000)] — Cô lập cổng mạng nội bộ trong `docker-compose.yml`: cổng `:5000..:5008`, `1433`, `6379`, `5672` không phơi ra ngoài host [NFR-SEC-0021] | Critical | Untested |
| 22 | `NFR-SEC-0022` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Cô lập cổng mạng nội bộ trong `docker-compose.yml`: cổng `:5000..:5008`, `1433`, `6379`, `5672` không phơi ra ngoài host [NFR-SEC-0022] | Critical | Untested |
| 23 | `NFR-SEC-0023` | Auth & Crypto [qua YARP Gateway (:8000)] — Refresh Token Cookie Security Attributes (`HttpOnly`, `Path=/api/auth`, `SameSite`, `Secure` theo môi trường) [NFR-SEC-0023] | Critical | Untested |
| 24 | `NFR-SEC-0024` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Refresh Token Cookie Security Attributes (`HttpOnly`, `Path=/api/auth`, `SameSite`, `Secure` theo môi trường) [NFR-SEC-0024] | Critical | Untested |
| 25 | `NFR-SEC-0025` | Auth & Crypto [qua YARP Gateway (:8000)] — Thu hồi chuỗi Refresh Token khi phát hiện tái sử dụng token đã xoay vòng (Refresh Token Reuse Attack) [NFR-SEC-0025] | Critical | Untested |
| 26 | `NFR-SEC-0026` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Thu hồi chuỗi Refresh Token khi phát hiện tái sử dụng token đã xoay vòng (Refresh Token Reuse Attack) [NFR-SEC-0026] | Critical | Untested |
| 27 | `NFR-SEC-0027` | Auth & Crypto [qua YARP Gateway (:8000)] — Thông báo lỗi đăng nhập đồng nhất chống rò rỉ sự tồn tại của Email/Username (Account Enumeration Prevention - `SEC-AUTH-03`) [NFR-SEC-0027] | Major | Untested |
| 28 | `NFR-SEC-0028` | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Thông báo lỗi đăng nhập đồng nhất chống rò rỉ sự tồn tại của Email/Username (Account Enumeration Prevention - `SEC-AUTH-03`) [NFR-SEC-0028] | Major | Untested |
| 29 | `NFR-SEC-0029` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Recipe Update/Delete: Member A thử `PUT/DELETE /api/recipes/{idOfMemberB}` [NFR-SEC-0029] | Critical | Untested |
| 30 | `NFR-SEC-0030` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Recipe Update/Delete: Member A thử `PUT/DELETE /api/recipes/{idOfMemberB}` [NFR-SEC-0030] | Critical | Untested |
| 31 | `NFR-SEC-0031` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Tip Update/Delete: Member A thử `PUT/DELETE /api/tips/{idOfMemberB}` [NFR-SEC-0031] | Critical | Untested |
| 32 | `NFR-SEC-0032` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Tip Update/Delete: Member A thử `PUT/DELETE /api/tips/{idOfMemberB}` [NFR-SEC-0032] | Critical | Untested |
| 33 | `NFR-SEC-0033` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Role Boundary `TipCreators`: `CHEF` thử `POST /api/tips` để tạo mẹo trái quy định SRS [NFR-SEC-0033] | Critical | Untested |
| 34 | `NFR-SEC-0034` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Role Boundary `TipCreators`: `CHEF` thử `POST /api/tips` để tạo mẹo trái quy định SRS [NFR-SEC-0034] | Critical | Untested |
| 35 | `NFR-SEC-0035` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Media Upload Ticket: Member B thử `POST /api/media/upload-ticket/{ticketOfMemberA}/complete` [NFR-SEC-0035] | Critical | Untested |
| 36 | `NFR-SEC-0036` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Media Upload Ticket: Member B thử `POST /api/media/upload-ticket/{ticketOfMemberA}/complete` [NFR-SEC-0036] | Critical | Untested |
| 37 | `NFR-SEC-0037` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Notification Inbox: Member A thử `PUT /api/notifications/{notifOfMemberB}/read` [NFR-SEC-0037] | Critical | Untested |
| 38 | `NFR-SEC-0038` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Notification Inbox: Member A thử `PUT /api/notifications/{notifOfMemberB}/read` [NFR-SEC-0038] | Critical | Untested |
| 39 | `NFR-SEC-0039` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Contest Winner: Member/Chef thử `PUT /api/contests/entries/4001/winner` [NFR-SEC-0039] | Critical | Untested |
| 40 | `NFR-SEC-0040` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Contest Winner: Member/Chef thử `PUT /api/contests/entries/4001/winner` [NFR-SEC-0040] | Critical | Untested |
| 41 | `NFR-SEC-0041` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Admin Broadcast & Schedules: Member/Chef thử `POST /api/notifications/admin/broadcast` [NFR-SEC-0041] | Critical | Untested |
| 42 | `NFR-SEC-0042` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Admin Broadcast & Schedules: Member/Chef thử `POST /api/notifications/admin/broadcast` [NFR-SEC-0042] | Critical | Untested |
| 43 | `NFR-SEC-0043` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation User Role Management: Member thử tự nâng quyền `PUT /api/users/admin/{ownId}/role` thành `ADMIN` [NFR-SEC-0043] | Critical | Untested |
| 44 | `NFR-SEC-0044` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation User Role Management: Member thử tự nâng quyền `PUT /api/users/admin/{ownId}/role` thành `ADMIN` [NFR-SEC-0044] | Critical | Untested |
| 45 | `NFR-SEC-0045` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Revenue Report: Member/Chef thử đọc `GET /api/users/admin/revenue` [NFR-SEC-0045] | Critical | Untested |
| 46 | `NFR-SEC-0046` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Revenue Report: Member/Chef thử đọc `GET /api/users/admin/revenue` [NFR-SEC-0046] | Critical | Untested |
| 47 | `NFR-SEC-0047` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Feedback Moderation: Member/Chef thử `DELETE /api/feedbacks/{id}` [NFR-SEC-0047] | Critical | Untested |
| 48 | `NFR-SEC-0048` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Feedback Moderation: Member/Chef thử `DELETE /api/feedbacks/{id}` [NFR-SEC-0048] | Critical | Untested |
| 49 | `NFR-SEC-0049` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-03 Paid Content Leakage trên `GET /api/recipes/{paidId}`: Kiểm tra raw JSON trả về cho Guest [NFR-SEC-0049] | Critical | Untested |
| 50 | `NFR-SEC-0050` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-03 Paid Content Leakage trên `GET /api/recipes/{paidId}`: Kiểm tra raw JSON trả về cho Guest [NFR-SEC-0050] | Critical | Untested |
| 51 | `NFR-SEC-0051` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-03 Paid Content Leakage trên danh sách `GET /api/recipes` & `/api/recipes/paged` & `/api/tips` [NFR-SEC-0051] | Critical | Untested |
| 52 | `NFR-SEC-0052` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-03 Paid Content Leakage trên danh sách `GET /api/recipes` & `/api/recipes/paged` & `/api/tips` [NFR-SEC-0052] | Critical | Untested |
| 53 | `NFR-SEC-0053` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-04 Expired Subscription Enforcement: Member có JWT còn hạn 30 phút nhưng gói VIP vừa hết hạn ở giây trước [NFR-SEC-0053] | Critical | Untested |
| 54 | `NFR-SEC-0054` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-04 Expired Subscription Enforcement: Member có JWT còn hạn 30 phút nhưng gói VIP vừa hết hạn ở giây trước [NFR-SEC-0054] | Critical | Untested |
| 55 | `NFR-SEC-0055` | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-PAY-02 Server-Authoritative Pricing: Sửa payload đăng ký/gia hạn gửi `amount: 0.01` hoặc `planType: 'YEARLY', price: 1` [NFR-SEC-0055] | Critical | Untested |
| 56 | `NFR-SEC-0056` | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-PAY-02 Server-Authoritative Pricing: Sửa payload đăng ký/gia hạn gửi `amount: 0.01` hoặc `planType: 'YEARLY', price: 1` [NFR-SEC-0056] | Critical | Untested |
| 57 | `NFR-SEC-0057` | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-02 SQL Injection trên tham số `search` của `/api/recipes` & `/api/tips` [NFR-SEC-0057] | Critical | Untested |
| 58 | `NFR-SEC-0058` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-02 SQL Injection trên tham số `search` của `/api/recipes` & `/api/tips` [NFR-SEC-0058] | Critical | Untested |
| 59 | `NFR-SEC-0059` | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-02 SQL Injection trên `emailOrUsername` khi đăng nhập `/api/auth/login` [NFR-SEC-0059] | Critical | Untested |
| 60 | `NFR-SEC-0060` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-02 SQL Injection trên `emailOrUsername` khi đăng nhập `/api/auth/login` [NFR-SEC-0060] | Critical | Untested |
| 61 | `NFR-SEC-0061` | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-02 SQL Injection trên bộ lọc/tìm kiếm thành viên Admin `/api/users/admin` [NFR-SEC-0061] | Critical | Untested |
| 62 | `NFR-SEC-0062` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-02 SQL Injection trên bộ lọc/tìm kiếm thành viên Admin `/api/users/admin` [NFR-SEC-0062] | Critical | Untested |
| 63 | `NFR-SEC-0063` | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `Recipe.Title`, `Ingredients`, `CookingProcedure` [NFR-SEC-0063] | Critical | Untested |
| 64 | `NFR-SEC-0064` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `Recipe.Title`, `Ingredients`, `CookingProcedure` [NFR-SEC-0064] | Critical | Untested |
| 65 | `NFR-SEC-0065` | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `Tip.Title` và `Tip.Content` (hiển thị trong Modal `/tips`) [NFR-SEC-0065] | Critical | Untested |
| 66 | `NFR-SEC-0066` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `Tip.Title` và `Tip.Content` (hiển thị trong Modal `/tips`) [NFR-SEC-0066] | Critical | Untested |
| 67 | `NFR-SEC-0067` | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `ContestEntry` (`guestName`, `title`, `ingredients`) và `Announcement` [NFR-SEC-0067] | Critical | Untested |
| 68 | `NFR-SEC-0068` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `ContestEntry` (`guestName`, `title`, `ingredients`) và `Announcement` [NFR-SEC-0068] | Critical | Untested |
| 69 | `NFR-SEC-0069` | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `Feedback` / `RecipeComment` và `Notification` broadcast [NFR-SEC-0069] | Critical | Untested |
| 70 | `NFR-SEC-0070` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `Feedback` / `RecipeComment` và `Notification` broadcast [NFR-SEC-0070] | Critical | Untested |
| 71 | `NFR-SEC-0071` | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn URL `javascript:alert(document.cookie)` trong `videoUrl` & `imageUrl` [NFR-SEC-0071] | Critical | Untested |
| 72 | `NFR-SEC-0072` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn URL `javascript:alert(document.cookie)` trong `videoUrl` & `imageUrl` [NFR-SEC-0072] | Critical | Untested |
| 73 | `NFR-SEC-0073` | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn giao thức `data:text/html;base64,...` trong `imageUrl`, `thumbnailUrl`, `videoUrl` [NFR-SEC-0073] | Critical | Untested |
| 74 | `NFR-SEC-0074` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn giao thức `data:text/html;base64,...` trong `imageUrl`, `thumbnailUrl`, `videoUrl` [NFR-SEC-0074] | Critical | Untested |
| 75 | `NFR-SEC-0075` | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn giao thức không mã hóa `http://` (Mixed Content / MITM) [NFR-SEC-0075] | Major | Untested |
| 76 | `NFR-SEC-0076` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn giao thức không mã hóa `http://` (Mixed Content / MITM) [NFR-SEC-0076] | Major | Untested |
| 77 | `NFR-SEC-0077` | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn URL chứa thông tin xác thực nhúng `https://user:pass@evil.com/img.jpg` [NFR-SEC-0077] | Major | Untested |
| 78 | `NFR-SEC-0078` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn URL chứa thông tin xác thực nhúng `https://user:pass@evil.com/img.jpg` [NFR-SEC-0078] | Major | Untested |
| 79 | `NFR-SEC-0079` | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Path Traversal: Chặn `/uploads/../../appsettings.json` và `/api/upload/..\secrets` [NFR-SEC-0079] | Critical | Untested |
| 80 | `NFR-SEC-0080` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Path Traversal: Chặn `/uploads/../../appsettings.json` và `/api/upload/..\secrets` [NFR-SEC-0080] | Critical | Untested |
| 81 | `NFR-SEC-0081` | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeInternalPath Open Redirect: Chặn `//evil.com`, `https://evil.com`, `/\evil.com` và ký tự điều khiển CRLF `\r\n` [NFR-SEC-0081] | Critical | Untested |
| 82 | `NFR-SEC-0082` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeInternalPath Open Redirect: Chặn `//evil.com`, `https://evil.com`, `/\evil.com` và ký tự điều khiển CRLF `\r\n` [NFR-SEC-0082] | Critical | Untested |
| 83 | `NFR-SEC-0083` | Input & Injection [Tầng API Backend qua YARP Gateway] — Video Embed Domain Spoofing: Chặn tên miền giả mạo `https://youtube.com.attacker.test/watch?v=dQw4w9WgXcQ` [NFR-SEC-0083] | Critical | Untested |
| 84 | `NFR-SEC-0084` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Video Embed Domain Spoofing: Chặn tên miền giả mạo `https://youtube.com.attacker.test/watch?v=dQw4w9WgXcQ` [NFR-SEC-0084] | Critical | Untested |
| 85 | `NFR-SEC-0085` | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-04 File Upload Whitelist: Từ chối tệp thực thi / script giả danh ảnh (`.svg` chứa JS, `.html`, `.exe`, `.php`, `.aspx`) [NFR-SEC-0085] | Critical | Untested |
| 86 | `NFR-SEC-0086` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-04 File Upload Whitelist: Từ chối tệp thực thi / script giả danh ảnh (`.svg` chứa JS, `.html`, `.exe`, `.php`, `.aspx`) [NFR-SEC-0086] | Critical | Untested |
| 87 | `NFR-SEC-0087` | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-04 Kiểm toán Giới hạn Kích thước Upload: Đối chiếu SRS `<= 2 MB` cho ảnh vs cấu hình `mediaUpload.js` `100 MB` và `MediaController` [NFR-SEC-0087] | Major | Untested |
| 88 | `NFR-SEC-0088` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-04 Kiểm toán Giới hạn Kích thước Upload: Đối chiếu SRS `<= 2 MB` cho ảnh vs cấu hình `mediaUpload.js` `100 MB` và `MediaController` [NFR-SEC-0088] | Major | Untested |
| 89 | `NFR-SEC-0089` | Input & Injection [Tầng API Backend qua YARP Gateway] — Cloudinary Signature Tampering & SSRF trên `CompleteUpload`: Chặn `publicId` hoặc `version`/`signature` bị chỉnh sửa [NFR-SEC-0089] | Critical | Untested |
| 90 | `NFR-SEC-0090` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Cloudinary Signature Tampering & SSRF trên `CompleteUpload`: Chặn `publicId` hoặc `version`/`signature` bị chỉnh sửa [NFR-SEC-0090] | Critical | Untested |
| 91 | `NFR-SEC-0091` | Input & Injection [Tầng API Backend qua YARP Gateway] — Browser Credential Isolation khi upload thẳng lên đám mây: `fetch(ticket.uploadUrl, { credentials: 'omit' })` [NFR-SEC-0091] | Critical | Untested |
| 92 | `NFR-SEC-0092` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Browser Credential Isolation khi upload thẳng lên đám mây: `fetch(ticket.uploadUrl, { credentials: 'omit' })` [NFR-SEC-0092] | Critical | Untested |
| 93 | `NFR-SEC-0093` | Input & Injection [Tầng API Backend qua YARP Gateway] — JSON Deserialization Bomb / Deeply Nested JSON (128 cấp lồng nhau) gửi tới Gateway và các API POST [NFR-SEC-0093] | Major | Untested |
| 94 | `NFR-SEC-0094` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — JSON Deserialization Bomb / Deeply Nested JSON (128 cấp lồng nhau) gửi tới Gateway và các API POST [NFR-SEC-0094] | Major | Untested |
| 95 | `NFR-SEC-0095` | Input & Injection [Tầng API Backend qua YARP Gateway] — HTTP Verb Tampering & Content-Type Enforcement (`text/plain` gửi vào endpoint JSON để né CORS preflight) [NFR-SEC-0095] | Critical | Untested |
| 96 | `NFR-SEC-0096` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — HTTP Verb Tampering & Content-Type Enforcement (`text/plain` gửi vào endpoint JSON để né CORS preflight) [NFR-SEC-0096] | Critical | Untested |
| 97 | `NFR-SEC-0097` | Input & Injection [Tầng API Backend qua YARP Gateway] — Unicode Null-Byte (`\u0000`) & Overlong Input (50.000 ký tự) trong các trường DTO [NFR-SEC-0097] | Major | Untested |
| 98 | `NFR-SEC-0098` | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Unicode Null-Byte (`\u0000`) & Overlong Input (50.000 ký tự) trong các trường DTO [NFR-SEC-0098] | Major | Untested |
| 99 | `NFR-SEC-0099` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb` [NFR-SEC-0099] | Critical | Untested |
| 100 | `NFR-SEC-0100` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb` [NFR-SEC-0100] | Critical | Untested |
| 101 | `NFR-SEC-0101` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb` [NFR-SEC-0101] | Critical | Untested |
| 102 | `NFR-SEC-0102` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads [NFR-SEC-0102] | Critical | Untested |
| 103 | `NFR-SEC-0103` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads [NFR-SEC-0103] | Critical | Untested |
| 104 | `NFR-SEC-0104` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads [NFR-SEC-0104] | Critical | Untested |
| 105 | `NFR-SEC-0105` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query [NFR-SEC-0105] | Critical | Untested |
| 106 | `NFR-SEC-0106` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query [NFR-SEC-0106] | Critical | Untested |
| 107 | `NFR-SEC-0107` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query [NFR-SEC-0107] | Critical | Untested |
| 108 | `NFR-SEC-0108` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên [NFR-SEC-0108] | Critical | Untested |
| 109 | `NFR-SEC-0109` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên [NFR-SEC-0109] | Critical | Untested |
| 110 | `NFR-SEC-0110` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên [NFR-SEC-0110] | Critical | Untested |
| 111 | `NFR-SEC-0111` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000` [NFR-SEC-0111] | Critical | Untested |
| 112 | `NFR-SEC-0112` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000` [NFR-SEC-0112] | Critical | Untested |
| 113 | `NFR-SEC-0113` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000` [NFR-SEC-0113] | Critical | Untested |
| 114 | `NFR-SEC-0114` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống [NFR-SEC-0114] | Critical | Untested |
| 115 | `NFR-SEC-0115` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống [NFR-SEC-0115] | Critical | Untested |
| 116 | `NFR-SEC-0116` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống [NFR-SEC-0116] | Critical | Untested |
| 117 | `NFR-SEC-0117` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly` [NFR-SEC-0117] | Critical | Untested |
| 118 | `NFR-SEC-0118` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly` [NFR-SEC-0118] | Critical | Untested |
| 119 | `NFR-SEC-0119` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly` [NFR-SEC-0119] | Critical | Untested |
| 120 | `NFR-SEC-0120` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40) [NFR-SEC-0120] | Critical | Untested |
| 121 | `NFR-SEC-0121` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40) [NFR-SEC-0121] | Critical | Untested |
| 122 | `NFR-SEC-0122` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40) [NFR-SEC-0122] | Critical | Untested |
| 123 | `NFR-SEC-0123` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`) [NFR-SEC-0123] | Major | Untested |
| 124 | `NFR-SEC-0124` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`) [NFR-SEC-0124] | Major | Untested |
| 125 | `NFR-SEC-0125` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`) [NFR-SEC-0125] | Major | Untested |
| 126 | `NFR-SEC-0126` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút) [NFR-SEC-0126] | Critical | Untested |
| 127 | `NFR-SEC-0127` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút) [NFR-SEC-0127] | Critical | Untested |
| 128 | `NFR-SEC-0128` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút) [NFR-SEC-0128] | Critical | Untested |
| 129 | `NFR-SEC-0129` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự) [NFR-SEC-0129] | Major | Untested |
| 130 | `NFR-SEC-0130` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự) [NFR-SEC-0130] | Major | Untested |
| 131 | `NFR-SEC-0131` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự) [NFR-SEC-0131] | Major | Untested |
| 132 | `NFR-SEC-0132` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP) [NFR-SEC-0132] | Major | Untested |
| 133 | `NFR-SEC-0133` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP) [NFR-SEC-0133] | Major | Untested |
| 134 | `NFR-SEC-0134` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP) [NFR-SEC-0134] | Major | Untested |
| 135 | `NFR-SEC-0135` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role) [NFR-SEC-0135] | Major | Untested |
| 136 | `NFR-SEC-0136` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role) [NFR-SEC-0136] | Major | Untested |
| 137 | `NFR-SEC-0137` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role) [NFR-SEC-0137] | Major | Untested |
| 138 | `NFR-SEC-0138` | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`) [NFR-SEC-0138] | Critical | Untested |
| 139 | `NFR-SEC-0139` | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`) [NFR-SEC-0139] | Critical | Untested |
| 140 | `NFR-SEC-0140` | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`) [NFR-SEC-0140] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NFR-SEC-0001 — Auth & Crypto [qua YARP Gateway (:8000)] — SEC-AUTH-01: Mật khẩu người dùng trong `JamesThewDb.Users` luôn băm bằng BCrypt có salt riêng (`$2a$`/`$2b$`), không lưu plaintext [NFR-SEC-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0001 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — SEC-AUTH-01: Mật khẩu người dùng trong `JamesThewDb.Users` luôn băm bằng BCrypt có salt riêng (`$2a$`/`$2b$`), không lưu plaintext [NFR-SEC-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): SEC-AUTH-01: Mật khẩu người dùng trong `JamesThewDb.Users` luôn băm bằng BCrypt có salt riêng (`$2a$`/`$2b$`), không lưu plaintext. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Đăng ký 2 tài khoản dùng cùng mật khẩu `'ChefPass2026!'` -> truy vấn cột `PasswordHash`.<br>2. Thực thi kịch bản 'SEC-AUTH-01: Mật khẩu người dùng trong `JamesThewDb.Users` luôn băm bằng BCrypt có salt riêng (`$2a$`/`$2b$`), không lưu plaintext' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Đăng ký 2 tài khoản dùng cùng mật khẩu `'ChefPass2026!'` -> truy vấn cột `PasswordHash` |
| 8 | **Kết quả mong đợi** | 2 chuỗi hash khác nhau hoàn toàn nhờ random salt; độ dài chuẩn 60 ký tự BCrypt; không nơi nào lưu mật khẩu rõ. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 2. NFR-SEC-0002 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — SEC-AUTH-01: Mật khẩu người dùng trong `JamesThewDb.Users` luôn băm bằng BCrypt có salt riêng (`$2a$`/`$2b$`), không lưu plaintext [NFR-SEC-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0002 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — SEC-AUTH-01: Mật khẩu người dùng trong `JamesThewDb.Users` luôn băm bằng BCrypt có salt riêng (`$2a$`/`$2b$`), không lưu plaintext [NFR-SEC-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): SEC-AUTH-01: Mật khẩu người dùng trong `JamesThewDb.Users` luôn băm bằng BCrypt có salt riêng (`$2a$`/`$2b$`), không lưu plaintext. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Đăng ký 2 tài khoản dùng cùng mật khẩu `'ChefPass2026!'` -> truy vấn cột `PasswordHash`.<br>2. Thực thi kịch bản 'SEC-AUTH-01: Mật khẩu người dùng trong `JamesThewDb.Users` luôn băm bằng BCrypt có salt riêng (`$2a$`/`$2b$`), không lưu plaintext' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Đăng ký 2 tài khoản dùng cùng mật khẩu `'ChefPass2026!'` -> truy vấn cột `PasswordHash` |
| 8 | **Kết quả mong đợi** | 2 chuỗi hash khác nhau hoàn toàn nhờ random salt; độ dài chuẩn 60 ký tự BCrypt; không nơi nào lưu mật khẩu rõ. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 3. NFR-SEC-0003 — Auth & Crypto [qua YARP Gateway (:8000)] — SEC-AUTH-02: `JwtKeyValidator` chặn khởi động toàn bộ service nếu `Jwt:Key` < 32 UTF-8 bytes (256-bit) hoặc toàn khoảng trắng [NFR-SEC-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0003 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — SEC-AUTH-02: `JwtKeyValidator` chặn khởi động toàn bộ service nếu `Jwt:Key` < 32 UTF-8 bytes (256-bit) hoặc toàn khoảng trắng [NFR-SEC-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): SEC-AUTH-02: `JwtKeyValidator` chặn khởi động toàn bộ service nếu `Jwt:Key` < 32 UTF-8 bytes (256-bit) hoặc toàn khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Khởi chạy service với khóa 31 byte và khóa 40 dấu cách.<br>2. Thực thi kịch bản 'SEC-AUTH-02: `JwtKeyValidator` chặn khởi động toàn bộ service nếu `Jwt:Key` < 32 UTF-8 bytes (256-bit) hoặc toàn khoảng trắng' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Khởi chạy service với khóa 31 byte và khóa 40 dấu cách |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException` ngay lúc boot; không cho phép ký JWT bằng khóa yếu. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 4. NFR-SEC-0004 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — SEC-AUTH-02: `JwtKeyValidator` chặn khởi động toàn bộ service nếu `Jwt:Key` < 32 UTF-8 bytes (256-bit) hoặc toàn khoảng trắng [NFR-SEC-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0004 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — SEC-AUTH-02: `JwtKeyValidator` chặn khởi động toàn bộ service nếu `Jwt:Key` < 32 UTF-8 bytes (256-bit) hoặc toàn khoảng trắng [NFR-SEC-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): SEC-AUTH-02: `JwtKeyValidator` chặn khởi động toàn bộ service nếu `Jwt:Key` < 32 UTF-8 bytes (256-bit) hoặc toàn khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Khởi chạy service với khóa 31 byte và khóa 40 dấu cách.<br>2. Thực thi kịch bản 'SEC-AUTH-02: `JwtKeyValidator` chặn khởi động toàn bộ service nếu `Jwt:Key` < 32 UTF-8 bytes (256-bit) hoặc toàn khoảng trắng' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Khởi chạy service với khóa 31 byte và khóa 40 dấu cách |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException` ngay lúc boot; không cho phép ký JWT bằng khóa yếu. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 5. NFR-SEC-0005 — Auth & Crypto [qua YARP Gateway (:8000)] — JWT Algorithm Confusion (`alg: none` & `alg: HS384/RS256` giả mạo) bị từ chối `401` tại Gateway và cả 8 microservice [NFR-SEC-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0005 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — JWT Algorithm Confusion (`alg: none` & `alg: HS384/RS256` giả mạo) bị từ chối `401` tại Gateway và cả 8 microservice [NFR-SEC-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): JWT Algorithm Confusion (`alg: none` & `alg: HS384/RS256` giả mạo) bị từ chối `401` tại Gateway và cả 8 microservice. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Gửi header `Authorization: Bearer <alg=none token>` tới `/api/users/profile` và `/api/recipes/my-recipes`.<br>2. Thực thi kịch bản 'JWT Algorithm Confusion (`alg: none` & `alg: HS384/RS256` giả mạo) bị từ chối `401` tại Gateway và cả 8 microservice' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Gửi header `Authorization: Bearer <alg=none token>` tới `/api/users/profile` và `/api/recipes/my-recipes` |
| 8 | **Kết quả mong đợi** | `ValidateIssuerSigningKey = true` từ chối token; Gateway hạ `X-User-Role` về `GUEST` và service trả `401 Unauthorized`. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 6. NFR-SEC-0006 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT Algorithm Confusion (`alg: none` & `alg: HS384/RS256` giả mạo) bị từ chối `401` tại Gateway và cả 8 microservice [NFR-SEC-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0006 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT Algorithm Confusion (`alg: none` & `alg: HS384/RS256` giả mạo) bị từ chối `401` tại Gateway và cả 8 microservice [NFR-SEC-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): JWT Algorithm Confusion (`alg: none` & `alg: HS384/RS256` giả mạo) bị từ chối `401` tại Gateway và cả 8 microservice. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Gửi header `Authorization: Bearer <alg=none token>` tới `/api/users/profile` và `/api/recipes/my-recipes`.<br>2. Thực thi kịch bản 'JWT Algorithm Confusion (`alg: none` & `alg: HS384/RS256` giả mạo) bị từ chối `401` tại Gateway và cả 8 microservice' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Gửi header `Authorization: Bearer <alg=none token>` tới `/api/users/profile` và `/api/recipes/my-recipes` |
| 8 | **Kết quả mong đợi** | `ValidateIssuerSigningKey = true` từ chối token; Gateway hạ `X-User-Role` về `GUEST` và service trả `401 Unauthorized`. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 7. NFR-SEC-0007 — Auth & Crypto [qua YARP Gateway (:8000)] — JWT Role Claim Tampering: Sửa payload `role: 'MEMBER'` thành `role: 'ADMIN'` mà không có khóa bí mật `JWT_KEY` [NFR-SEC-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0007 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — JWT Role Claim Tampering: Sửa payload `role: 'MEMBER'` thành `role: 'ADMIN'` mà không có khóa bí mật `JWT_KEY` [NFR-SEC-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): JWT Role Claim Tampering: Sửa payload `role: 'MEMBER'` thành `role: 'ADMIN'` mà không có khóa bí mật `JWT_KEY`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Tampered base64 payload gửi tới `/api/users/admin` và `/api/notifications/admin/broadcast`.<br>2. Thực thi kịch bản 'JWT Role Claim Tampering: Sửa payload `role: 'MEMBER'` thành `role: 'ADMIN'` mà không có khóa bí mật `JWT_KEY`' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Tampered base64 payload gửi tới `/api/users/admin` và `/api/notifications/admin/broadcast` |
| 8 | **Kết quả mong đợi** | Chữ ký HMAC-SHA256 không khớp -> từ chối `401 Unauthorized`; không có hành động Admin nào được thực thi. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 8. NFR-SEC-0008 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT Role Claim Tampering: Sửa payload `role: 'MEMBER'` thành `role: 'ADMIN'` mà không có khóa bí mật `JWT_KEY` [NFR-SEC-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0008 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT Role Claim Tampering: Sửa payload `role: 'MEMBER'` thành `role: 'ADMIN'` mà không có khóa bí mật `JWT_KEY` [NFR-SEC-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): JWT Role Claim Tampering: Sửa payload `role: 'MEMBER'` thành `role: 'ADMIN'` mà không có khóa bí mật `JWT_KEY`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Tampered base64 payload gửi tới `/api/users/admin` và `/api/notifications/admin/broadcast`.<br>2. Thực thi kịch bản 'JWT Role Claim Tampering: Sửa payload `role: 'MEMBER'` thành `role: 'ADMIN'` mà không có khóa bí mật `JWT_KEY`' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Tampered base64 payload gửi tới `/api/users/admin` và `/api/notifications/admin/broadcast` |
| 8 | **Kết quả mong đợi** | Chữ ký HMAC-SHA256 không khớp -> từ chối `401 Unauthorized`; không có hành động Admin nào được thực thi. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 9. NFR-SEC-0009 — Auth & Crypto [qua YARP Gateway (:8000)] — JWT Issuer / Audience Mismatch (`iss != JamesThewApi` hoặc `aud != JamesThewClient`) bị từ chối dù ký đúng khóa [NFR-SEC-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0009 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — JWT Issuer / Audience Mismatch (`iss != JamesThewApi` hoặc `aud != JamesThewClient`) bị từ chối dù ký đúng khóa [NFR-SEC-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): JWT Issuer / Audience Mismatch (`iss != JamesThewApi` hoặc `aud != JamesThewClient`) bị từ chối dù ký đúng khóa. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Ký token bằng đúng `JWT_KEY` nhưng `iss='OtherApp'`.<br>2. Thực thi kịch bản 'JWT Issuer / Audience Mismatch (`iss != JamesThewApi` hoặc `aud != JamesThewClient`) bị từ chối dù ký đúng khóa' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Ký token bằng đúng `JWT_KEY` nhưng `iss='OtherApp'` |
| 8 | **Kết quả mong đợi** | `ValidateIssuer=true` và `ValidateAudience=true` chặn hoàn toàn token ngoại lai. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 10. NFR-SEC-0010 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT Issuer / Audience Mismatch (`iss != JamesThewApi` hoặc `aud != JamesThewClient`) bị từ chối dù ký đúng khóa [NFR-SEC-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0010 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT Issuer / Audience Mismatch (`iss != JamesThewApi` hoặc `aud != JamesThewClient`) bị từ chối dù ký đúng khóa [NFR-SEC-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): JWT Issuer / Audience Mismatch (`iss != JamesThewApi` hoặc `aud != JamesThewClient`) bị từ chối dù ký đúng khóa. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Ký token bằng đúng `JWT_KEY` nhưng `iss='OtherApp'`.<br>2. Thực thi kịch bản 'JWT Issuer / Audience Mismatch (`iss != JamesThewApi` hoặc `aud != JamesThewClient`) bị từ chối dù ký đúng khóa' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Ký token bằng đúng `JWT_KEY` nhưng `iss='OtherApp'` |
| 8 | **Kết quả mong đợi** | `ValidateIssuer=true` và `ValidateAudience=true` chặn hoàn toàn token ngoại lai. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 11. NFR-SEC-0011 — Auth & Crypto [qua YARP Gateway (:8000)] — JWT hết hạn chính xác từng giây với `ClockSkew = TimeSpan.Zero` trên `GatewayTokenPropagationMiddleware` [NFR-SEC-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0011 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — JWT hết hạn chính xác từng giây với `ClockSkew = TimeSpan.Zero` trên `GatewayTokenPropagationMiddleware` [NFR-SEC-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): JWT hết hạn chính xác từng giây với `ClockSkew = TimeSpan.Zero` trên `GatewayTokenPropagationMiddleware`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Token quá hạn đúng 1 giây (`exp = now - 1s`).<br>2. Thực thi kịch bản 'JWT hết hạn chính xác từng giây với `ClockSkew = TimeSpan.Zero` trên `GatewayTokenPropagationMiddleware`' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Token quá hạn đúng 1 giây (`exp = now - 1s`) |
| 8 | **Kết quả mong đợi** | Gateway đánh dấu token hết hạn ngay lập tức (`ClockSkew = TimeSpan.Zero`), hạ role về `GUEST`. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 12. NFR-SEC-0012 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT hết hạn chính xác từng giây với `ClockSkew = TimeSpan.Zero` trên `GatewayTokenPropagationMiddleware` [NFR-SEC-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0012 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — JWT hết hạn chính xác từng giây với `ClockSkew = TimeSpan.Zero` trên `GatewayTokenPropagationMiddleware` [NFR-SEC-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): JWT hết hạn chính xác từng giây với `ClockSkew = TimeSpan.Zero` trên `GatewayTokenPropagationMiddleware`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Token quá hạn đúng 1 giây (`exp = now - 1s`).<br>2. Thực thi kịch bản 'JWT hết hạn chính xác từng giây với `ClockSkew = TimeSpan.Zero` trên `GatewayTokenPropagationMiddleware`' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Token quá hạn đúng 1 giây (`exp = now - 1s`) |
| 8 | **Kết quả mong đợi** | Gateway đánh dấu token hết hạn ngay lập tức (`ClockSkew = TimeSpan.Zero`), hạ role về `GUEST`. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 13. NFR-SEC-0013 — Auth & Crypto [qua YARP Gateway (:8000)] — Chống giả mạo header `X-User-Role: ADMIN` và `X-Subscription-Active: true` từ client bên ngoài gửi vào Gateway [NFR-SEC-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0013 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — Chống giả mạo header `X-User-Role: ADMIN` và `X-Subscription-Active: true` từ client bên ngoài gửi vào Gateway [NFR-SEC-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): Chống giả mạo header `X-User-Role: ADMIN` và `X-Subscription-Active: true` từ client bên ngoài gửi vào Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Guest gửi request không JWT kèm `X-User-Role: ADMIN` và `X-Subscription-Active: true` tới Gateway `:8000`.<br>2. Thực thi kịch bản 'Chống giả mạo header `X-User-Role: ADMIN` và `X-Subscription-Active: true` từ client bên ngoài gửi vào Gateway' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Guest gửi request không JWT kèm `X-User-Role: ADMIN` và `X-Subscription-Active: true` tới Gateway `:8000` |
| 8 | **Kết quả mong đợi** | Dòng 71–72 `GatewayTokenPropagationMiddleware` ghi đè cứng `UserRole='GUEST'` và `SubscriptionActive='false'`, chặn leo thang đặc quyền. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 14. NFR-SEC-0014 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Chống giả mạo header `X-User-Role: ADMIN` và `X-Subscription-Active: true` từ client bên ngoài gửi vào Gateway [NFR-SEC-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0014 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Chống giả mạo header `X-User-Role: ADMIN` và `X-Subscription-Active: true` từ client bên ngoài gửi vào Gateway [NFR-SEC-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): Chống giả mạo header `X-User-Role: ADMIN` và `X-Subscription-Active: true` từ client bên ngoài gửi vào Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Guest gửi request không JWT kèm `X-User-Role: ADMIN` và `X-Subscription-Active: true` tới Gateway `:8000`.<br>2. Thực thi kịch bản 'Chống giả mạo header `X-User-Role: ADMIN` và `X-Subscription-Active: true` từ client bên ngoài gửi vào Gateway' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Guest gửi request không JWT kèm `X-User-Role: ADMIN` và `X-Subscription-Active: true` tới Gateway `:8000` |
| 8 | **Kết quả mong đợi** | Dòng 71–72 `GatewayTokenPropagationMiddleware` ghi đè cứng `UserRole='GUEST'` và `SubscriptionActive='false'`, chặn leo thang đặc quyền. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 15. NFR-SEC-0015 — Auth & Crypto [qua YARP Gateway (:8000)] — Kiểm toán Bảo mật Senior QA: Client bên ngoài chèn lậu `X-User-Id: 1` và `X-User-Email: admin@jamesthew.com` khi KHÔNG gửi JWT! [NFR-SEC-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0015 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — Kiểm toán Bảo mật Senior QA: Client bên ngoài chèn lậu `X-User-Id: 1` và `X-User-Email: admin@jamesthew.com` khi KHÔNG gửi JWT! [NFR-SEC-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): Kiểm toán Bảo mật Senior QA: Client bên ngoài chèn lậu `X-User-Id: 1` và `X-User-Email: admin@jamesthew.com` khi KHÔNG gửi JWT!. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Gửi request không `Authorization` nhưng gắn `X-User-Id: 1`, `X-User-Email: admin@jamesthew.com` qua Gateway.<br>2. Thực thi kịch bản 'Kiểm toán Bảo mật Senior QA: Client bên ngoài chèn lậu `X-User-Id: 1` và `X-User-Email: admin@jamesthew.com` khi KHÔNG gửi JWT!' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Gửi request không `Authorization` nhưng gắn `X-User-Id: 1`, `X-User-Email: admin@jamesthew.com` qua Gateway |
| 8 | **Kết quả mong đợi** | Kiểm toán `GatewayTokenPropagationMiddleware.cs` L73–80: Gateway hiện chỉ ghi đè `UserId`/`UserEmail` trong `if (!string.IsNullOrEmpty(userId))` mà CHƯA gọi `Headers.Remove` khi `userId == null`! Cần xác minh mọi downstream service đều bắt buộc `[Authorize]` trên JWT và bổ sung `Remove` tại Gateway. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 16. NFR-SEC-0016 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Kiểm toán Bảo mật Senior QA: Client bên ngoài chèn lậu `X-User-Id: 1` và `X-User-Email: admin@jamesthew.com` khi KHÔNG gửi JWT! [NFR-SEC-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0016 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Kiểm toán Bảo mật Senior QA: Client bên ngoài chèn lậu `X-User-Id: 1` và `X-User-Email: admin@jamesthew.com` khi KHÔNG gửi JWT! [NFR-SEC-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): Kiểm toán Bảo mật Senior QA: Client bên ngoài chèn lậu `X-User-Id: 1` và `X-User-Email: admin@jamesthew.com` khi KHÔNG gửi JWT!. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Gửi request không `Authorization` nhưng gắn `X-User-Id: 1`, `X-User-Email: admin@jamesthew.com` qua Gateway.<br>2. Thực thi kịch bản 'Kiểm toán Bảo mật Senior QA: Client bên ngoài chèn lậu `X-User-Id: 1` và `X-User-Email: admin@jamesthew.com` khi KHÔNG gửi JWT!' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Gửi request không `Authorization` nhưng gắn `X-User-Id: 1`, `X-User-Email: admin@jamesthew.com` qua Gateway |
| 8 | **Kết quả mong đợi** | Kiểm toán `GatewayTokenPropagationMiddleware.cs` L73–80: Gateway hiện chỉ ghi đè `UserId`/`UserEmail` trong `if (!string.IsNullOrEmpty(userId))` mà CHƯA gọi `Headers.Remove` khi `userId == null`! Cần xác minh mọi downstream service đều bắt buộc `[Authorize]` trên JWT và bổ sung `Remove` tại Gateway. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 17. NFR-SEC-0017 — Auth & Crypto [qua YARP Gateway (:8000)] — Chống chèn lậu `X-User-Id` của người khác khi đang gửi kèm JWT hợp lệ của Member A (`UserId=105` nhưng gắn header `X-User-Id: 1`) [NFR-SEC-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0017 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — Chống chèn lậu `X-User-Id` của người khác khi đang gửi kèm JWT hợp lệ của Member A (`UserId=105` nhưng gắn header `X-User-Id: 1`) [NFR-SEC-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): Chống chèn lậu `X-User-Id` của người khác khi đang gửi kèm JWT hợp lệ của Member A (`UserId=105` nhưng gắn header `X-User-Id: 1`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): JWT của User 105 + header giả `X-User-Id: 1`.<br>2. Thực thi kịch bản 'Chống chèn lậu `X-User-Id` của người khác khi đang gửi kèm JWT hợp lệ của Member A (`UserId=105` nhưng gắn header `X-User-Id: 1`)' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; JWT của User 105 + header giả `X-User-Id: 1` |
| 8 | **Kết quả mong đợi** | Gateway giải mã JWT thấy `userId='105'` nên ghi đè header `X-User-Id` thành `'105'`, vô hiệu hóa header giả `'1'`. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 18. NFR-SEC-0018 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Chống chèn lậu `X-User-Id` của người khác khi đang gửi kèm JWT hợp lệ của Member A (`UserId=105` nhưng gắn header `X-User-Id: 1`) [NFR-SEC-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0018 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Chống chèn lậu `X-User-Id` của người khác khi đang gửi kèm JWT hợp lệ của Member A (`UserId=105` nhưng gắn header `X-User-Id: 1`) [NFR-SEC-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): Chống chèn lậu `X-User-Id` của người khác khi đang gửi kèm JWT hợp lệ của Member A (`UserId=105` nhưng gắn header `X-User-Id: 1`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): JWT của User 105 + header giả `X-User-Id: 1`.<br>2. Thực thi kịch bản 'Chống chèn lậu `X-User-Id` của người khác khi đang gửi kèm JWT hợp lệ của Member A (`UserId=105` nhưng gắn header `X-User-Id: 1`)' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; JWT của User 105 + header giả `X-User-Id: 1` |
| 8 | **Kết quả mong đợi** | Gateway giải mã JWT thấy `userId='105'` nên ghi đè header `X-User-Id` thành `'105'`, vô hiệu hóa header giả `'1'`. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 19. NFR-SEC-0019 — Auth & Crypto [qua YARP Gateway (:8000)] — Bảo vệ khóa nội bộ `X-Service-Key` giữa Identity <-> Billing <-> Payment: từ chối `401/403` khi thiếu hoặc sai khóa [NFR-SEC-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0019 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — Bảo vệ khóa nội bộ `X-Service-Key` giữa Identity <-> Billing <-> Payment: từ chối `401/403` khi thiếu hoặc sai khóa [NFR-SEC-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): Bảo vệ khóa nội bộ `X-Service-Key` giữa Identity <-> Billing <-> Payment: từ chối `401/403` khi thiếu hoặc sai khóa. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Gọi endpoint nội bộ Billing/Payment với `X-Service-Key: wrong_key` hoặc bỏ trống.<br>2. Thực thi kịch bản 'Bảo vệ khóa nội bộ `X-Service-Key` giữa Identity <-> Billing <-> Payment: từ chối `401/403` khi thiếu hoặc sai khóa' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Gọi endpoint nội bộ Billing/Payment với `X-Service-Key: wrong_key` hoặc bỏ trống |
| 8 | **Kết quả mong đợi** | Service đích từ chối ngay lập tức; không tạo giao dịch hay kích hoạt gói lậu. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 20. NFR-SEC-0020 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Bảo vệ khóa nội bộ `X-Service-Key` giữa Identity <-> Billing <-> Payment: từ chối `401/403` khi thiếu hoặc sai khóa [NFR-SEC-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0020 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Bảo vệ khóa nội bộ `X-Service-Key` giữa Identity <-> Billing <-> Payment: từ chối `401/403` khi thiếu hoặc sai khóa [NFR-SEC-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): Bảo vệ khóa nội bộ `X-Service-Key` giữa Identity <-> Billing <-> Payment: từ chối `401/403` khi thiếu hoặc sai khóa. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Gọi endpoint nội bộ Billing/Payment với `X-Service-Key: wrong_key` hoặc bỏ trống.<br>2. Thực thi kịch bản 'Bảo vệ khóa nội bộ `X-Service-Key` giữa Identity <-> Billing <-> Payment: từ chối `401/403` khi thiếu hoặc sai khóa' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Gọi endpoint nội bộ Billing/Payment với `X-Service-Key: wrong_key` hoặc bỏ trống |
| 8 | **Kết quả mong đợi** | Service đích từ chối ngay lập tức; không tạo giao dịch hay kích hoạt gói lậu. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 21. NFR-SEC-0021 — Auth & Crypto [qua YARP Gateway (:8000)] — Cô lập cổng mạng nội bộ trong `docker-compose.yml`: cổng `:5000..:5008`, `1433`, `6379`, `5672` không phơi ra ngoài host [NFR-SEC-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0021 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — Cô lập cổng mạng nội bộ trong `docker-compose.yml`: cổng `:5000..:5008`, `1433`, `6379`, `5672` không phơi ra ngoài host [NFR-SEC-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): Cô lập cổng mạng nội bộ trong `docker-compose.yml`: cổng `:5000..:5008`, `1433`, `6379`, `5672` không phơi ra ngoài host. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Kiểm tra cấu hình `ports` vs `expose` trên 12 services.<br>2. Thực thi kịch bản 'Cô lập cổng mạng nội bộ trong `docker-compose.yml`: cổng `:5000..:5008`, `1433`, `6379`, `5672` không phơi ra ngoài host' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Kiểm tra cấu hình `ports` vs `expose` trên 12 services |
| 8 | **Kết quả mong đợi** | Chỉ `frontend` và `gateway` mở `ports`; các microservice và DB/Redis/RabbitMQ chỉ dùng `expose` trong `jamesthew-internal-net`. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 22. NFR-SEC-0022 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Cô lập cổng mạng nội bộ trong `docker-compose.yml`: cổng `:5000..:5008`, `1433`, `6379`, `5672` không phơi ra ngoài host [NFR-SEC-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0022 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Cô lập cổng mạng nội bộ trong `docker-compose.yml`: cổng `:5000..:5008`, `1433`, `6379`, `5672` không phơi ra ngoài host [NFR-SEC-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): Cô lập cổng mạng nội bộ trong `docker-compose.yml`: cổng `:5000..:5008`, `1433`, `6379`, `5672` không phơi ra ngoài host. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Kiểm tra cấu hình `ports` vs `expose` trên 12 services.<br>2. Thực thi kịch bản 'Cô lập cổng mạng nội bộ trong `docker-compose.yml`: cổng `:5000..:5008`, `1433`, `6379`, `5672` không phơi ra ngoài host' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Kiểm tra cấu hình `ports` vs `expose` trên 12 services |
| 8 | **Kết quả mong đợi** | Chỉ `frontend` và `gateway` mở `ports`; các microservice và DB/Redis/RabbitMQ chỉ dùng `expose` trong `jamesthew-internal-net`. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 23. NFR-SEC-0023 — Auth & Crypto [qua YARP Gateway (:8000)] — Refresh Token Cookie Security Attributes (`HttpOnly`, `Path=/api/auth`, `SameSite`, `Secure` theo môi trường) [NFR-SEC-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0023 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — Refresh Token Cookie Security Attributes (`HttpOnly`, `Path=/api/auth`, `SameSite`, `Secure` theo môi trường) [NFR-SEC-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): Refresh Token Cookie Security Attributes (`HttpOnly`, `Path=/api/auth`, `SameSite`, `Secure` theo môi trường). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Kiểm tra header `Set-Cookie` từ `POST /api/auth/login` và `/api/auth/register`.<br>2. Thực thi kịch bản 'Refresh Token Cookie Security Attributes (`HttpOnly`, `Path=/api/auth`, `SameSite`, `Secure` theo môi trường)' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Kiểm tra header `Set-Cookie` từ `POST /api/auth/login` và `/api/auth/register` |
| 8 | **Kết quả mong đợi** | `document.cookie` trên trình duyệt KHÔNG đọc được `refreshToken` (chống đánh cắp qua XSS); cookie chỉ gửi tới đường dẫn `/api/auth`. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 24. NFR-SEC-0024 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Refresh Token Cookie Security Attributes (`HttpOnly`, `Path=/api/auth`, `SameSite`, `Secure` theo môi trường) [NFR-SEC-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0024 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Refresh Token Cookie Security Attributes (`HttpOnly`, `Path=/api/auth`, `SameSite`, `Secure` theo môi trường) [NFR-SEC-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): Refresh Token Cookie Security Attributes (`HttpOnly`, `Path=/api/auth`, `SameSite`, `Secure` theo môi trường). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Kiểm tra header `Set-Cookie` từ `POST /api/auth/login` và `/api/auth/register`.<br>2. Thực thi kịch bản 'Refresh Token Cookie Security Attributes (`HttpOnly`, `Path=/api/auth`, `SameSite`, `Secure` theo môi trường)' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Kiểm tra header `Set-Cookie` từ `POST /api/auth/login` và `/api/auth/register` |
| 8 | **Kết quả mong đợi** | `document.cookie` trên trình duyệt KHÔNG đọc được `refreshToken` (chống đánh cắp qua XSS); cookie chỉ gửi tới đường dẫn `/api/auth`. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 25. NFR-SEC-0025 — Auth & Crypto [qua YARP Gateway (:8000)] — Thu hồi chuỗi Refresh Token khi phát hiện tái sử dụng token đã xoay vòng (Refresh Token Reuse Attack) [NFR-SEC-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0025 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — Thu hồi chuỗi Refresh Token khi phát hiện tái sử dụng token đã xoay vòng (Refresh Token Reuse Attack) [NFR-SEC-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): Thu hồi chuỗi Refresh Token khi phát hiện tái sử dụng token đã xoay vòng (Refresh Token Reuse Attack). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): Kẻ tấn công phát lại `refreshToken` cũ sau khi nạn nhân đã rotate sang token mới.<br>2. Thực thi kịch bản 'Thu hồi chuỗi Refresh Token khi phát hiện tái sử dụng token đã xoay vòng (Refresh Token Reuse Attack)' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; Kẻ tấn công phát lại `refreshToken` cũ sau khi nạn nhân đã rotate sang token mới |
| 8 | **Kết quả mong đợi** | Server từ chối `401`, xóa cookie và thu hồi phiên để ngăn chiếm quyền duy trì. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 26. NFR-SEC-0026 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Thu hồi chuỗi Refresh Token khi phát hiện tái sử dụng token đã xoay vòng (Refresh Token Reuse Attack) [NFR-SEC-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0026 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Thu hồi chuỗi Refresh Token khi phát hiện tái sử dụng token đã xoay vòng (Refresh Token Reuse Attack) [NFR-SEC-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): Thu hồi chuỗi Refresh Token khi phát hiện tái sử dụng token đã xoay vòng (Refresh Token Reuse Attack). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): Kẻ tấn công phát lại `refreshToken` cũ sau khi nạn nhân đã rotate sang token mới.<br>2. Thực thi kịch bản 'Thu hồi chuỗi Refresh Token khi phát hiện tái sử dụng token đã xoay vòng (Refresh Token Reuse Attack)' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; Kẻ tấn công phát lại `refreshToken` cũ sau khi nạn nhân đã rotate sang token mới |
| 8 | **Kết quả mong đợi** | Server từ chối `401`, xóa cookie và thu hồi phiên để ngăn chiếm quyền duy trì. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 27. NFR-SEC-0027 — Auth & Crypto [qua YARP Gateway (:8000)] — Thông báo lỗi đăng nhập đồng nhất chống rò rỉ sự tồn tại của Email/Username (Account Enumeration Prevention - `SEC-AUTH-03`) [NFR-SEC-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0027 |
| 3 | **Tên kiểm thử** | Auth & Crypto [qua YARP Gateway (:8000)] — Thông báo lỗi đăng nhập đồng nhất chống rò rỉ sự tồn tại của Email/Username (Account Enumeration Prevention - `SEC-AUTH-03`) [NFR-SEC-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (qua YARP Gateway (:8000)): Thông báo lỗi đăng nhập đồng nhất chống rò rỉ sự tồn tại của Email/Username (Account Enumeration Prevention - `SEC-AUTH-03`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (qua YARP Gateway (:8000)): So sánh phản hồi `POST /api/auth/login` giữa email không tồn tại vs email đúng nhưng sai mật khẩu.<br>2. Thực thi kịch bản 'Thông báo lỗi đăng nhập đồng nhất chống rò rỉ sự tồn tại của Email/Username (Account Enumeration Prevention - `SEC-AUTH-03`)' và thu thập bằng chứng (qua YARP Gateway (:8000)).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='qua YARP Gateway (:8000)'; So sánh phản hồi `POST /api/auth/login` giữa email không tồn tại vs email đúng nhưng sai mật khẩu |
| 8 | **Kết quả mong đợi** | Cả hai trả cùng HTTP `401` với thông điệp chung, không tiết lộ `'Email không tồn tại'` hay `'Sai mật khẩu'` riêng biệt. (Kiểm chứng trực tiếp phản hồi HTTP status, headers chuyển tiếp và cookie tại cổng YARP Gateway (:8000).) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 28. NFR-SEC-0028 — Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Thông báo lỗi đăng nhập đồng nhất chống rò rỉ sự tồn tại của Email/Username (Account Enumeration Prevention - `SEC-AUTH-03`) [NFR-SEC-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0028 |
| 3 | **Tên kiểm thử** | Auth & Crypto [kiểm chứng Log & SQL State sau tấn công] — Thông báo lỗi đăng nhập đồng nhất chống rò rỉ sự tồn tại của Email/Username (Account Enumeration Prevention - `SEC-AUTH-03`) [NFR-SEC-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử bảo mật xác thực, mật mã và truyền định danh (kiểm chứng Log & SQL State sau tấn công): Thông báo lỗi đăng nhập đồng nhất chống rò rỉ sự tồn tại của Email/Username (Account Enumeration Prevention - `SEC-AUTH-03`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị vector kiểm thử trên môi trường cô lập (kiểm chứng Log & SQL State sau tấn công): So sánh phản hồi `POST /api/auth/login` giữa email không tồn tại vs email đúng nhưng sai mật khẩu.<br>2. Thực thi kịch bản 'Thông báo lỗi đăng nhập đồng nhất chống rò rỉ sự tồn tại của Email/Username (Account Enumeration Prevention - `SEC-AUTH-03`)' và thu thập bằng chứng (kiểm chứng Log & SQL State sau tấn công).<br>3. Đối chiếu yêu cầu SRS-03 & OWASP A02/A07. |
| 7 | **Dữ liệu để kiểm thử** | surface='kiểm chứng Log & SQL State sau tấn công'; So sánh phản hồi `POST /api/auth/login` giữa email không tồn tại vs email đúng nhưng sai mật khẩu |
| 8 | **Kết quả mong đợi** | Cả hai trả cùng HTTP `401` với thông điệp chung, không tiết lộ `'Email không tồn tại'` hay `'Sai mật khẩu'` riêng biệt. (Đối chiếu hậu kiểm trên SQL Server, bảng Outbox và structured container logs: 0 thay đổi trái phép và 0 dòng log rò rỉ khóa bí mật/token.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 29. NFR-SEC-0029 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Recipe Update/Delete: Member A thử `PUT/DELETE /api/recipes/{idOfMemberB}` [NFR-SEC-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0029 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Recipe Update/Delete: Member A thử `PUT/DELETE /api/recipes/{idOfMemberB}` [NFR-SEC-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-02 IDOR Recipe Update/Delete: Member A thử `PUT/DELETE /api/recipes/{idOfMemberB}`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (`PUT /api/recipes/510` với JWT Member A (AuthorId=105 != 106)) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); `PUT /api/recipes/510` với JWT Member A (AuthorId=105 != 106) |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-02 IDOR Recipe Update/Delete: Member A thử `PUT/DELETE /api/recipes/{idOfMemberB}`': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 30. NFR-SEC-0030 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Recipe Update/Delete: Member A thử `PUT/DELETE /api/recipes/{idOfMemberB}` [NFR-SEC-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0030 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Recipe Update/Delete: Member A thử `PUT/DELETE /api/recipes/{idOfMemberB}` [NFR-SEC-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-02 IDOR Recipe Update/Delete: Member A thử `PUT/DELETE /api/recipes/{idOfMemberB}`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (`PUT /api/recipes/510` với JWT Member A (AuthorId=105 != 106)) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; `PUT /api/recipes/510` với JWT Member A (AuthorId=105 != 106) |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: Trả `403 Forbidden`; bản ghi công thức 510 của Member B không thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 31. NFR-SEC-0031 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Tip Update/Delete: Member A thử `PUT/DELETE /api/tips/{idOfMemberB}` [NFR-SEC-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0031 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Tip Update/Delete: Member A thử `PUT/DELETE /api/tips/{idOfMemberB}` [NFR-SEC-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-02 IDOR Tip Update/Delete: Member A thử `PUT/DELETE /api/tips/{idOfMemberB}`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (`DELETE /api/tips/210` với JWT Member A) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); `DELETE /api/tips/210` với JWT Member A |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-02 IDOR Tip Update/Delete: Member A thử `PUT/DELETE /api/tips/{idOfMemberB}`': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 32. NFR-SEC-0032 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Tip Update/Delete: Member A thử `PUT/DELETE /api/tips/{idOfMemberB}` [NFR-SEC-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0032 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Tip Update/Delete: Member A thử `PUT/DELETE /api/tips/{idOfMemberB}` [NFR-SEC-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-02 IDOR Tip Update/Delete: Member A thử `PUT/DELETE /api/tips/{idOfMemberB}`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (`DELETE /api/tips/210` với JWT Member A) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; `DELETE /api/tips/210` với JWT Member A |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: Trả `403 Forbidden`; mẹo 210 còn nguyên vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 33. NFR-SEC-0033 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Role Boundary `TipCreators`: `CHEF` thử `POST /api/tips` để tạo mẹo trái quy định SRS [NFR-SEC-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0033 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Role Boundary `TipCreators`: `CHEF` thử `POST /api/tips` để tạo mẹo trái quy định SRS [NFR-SEC-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-01 Role Boundary `TipCreators`: `CHEF` thử `POST /api/tips` để tạo mẹo trái quy định SRS. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (`POST /api/tips` với JWT `CHEF`) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); `POST /api/tips` với JWT `CHEF` |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-01 Role Boundary `TipCreators`: `CHEF` thử `POST /api/tips` để tạo mẹo trái quy định SRS': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 34. NFR-SEC-0034 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Role Boundary `TipCreators`: `CHEF` thử `POST /api/tips` để tạo mẹo trái quy định SRS [NFR-SEC-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0034 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Role Boundary `TipCreators`: `CHEF` thử `POST /api/tips` để tạo mẹo trái quy định SRS [NFR-SEC-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-01 Role Boundary `TipCreators`: `CHEF` thử `POST /api/tips` để tạo mẹo trái quy định SRS. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (`POST /api/tips` với JWT `CHEF`) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; `POST /api/tips` với JWT `CHEF` |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: `catalog-service` từ chối `403 Forbidden` vì `TipCreators = ADMIN,MEMBER`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 35. NFR-SEC-0035 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Media Upload Ticket: Member B thử `POST /api/media/upload-ticket/{ticketOfMemberA}/complete` [NFR-SEC-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0035 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Media Upload Ticket: Member B thử `POST /api/media/upload-ticket/{ticketOfMemberA}/complete` [NFR-SEC-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-02 IDOR Media Upload Ticket: Member B thử `POST /api/media/upload-ticket/{ticketOfMemberA}/complete`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (`ticketId` thuộc User 105 nhưng gọi bằng JWT User 106) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); `ticketId` thuộc User 105 nhưng gọi bằng JWT User 106 |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-02 IDOR Media Upload Ticket: Member B thử `POST /api/media/upload-ticket/{ticketOfMemberA}/complete`': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 36. NFR-SEC-0036 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Media Upload Ticket: Member B thử `POST /api/media/upload-ticket/{ticketOfMemberA}/complete` [NFR-SEC-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0036 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Media Upload Ticket: Member B thử `POST /api/media/upload-ticket/{ticketOfMemberA}/complete` [NFR-SEC-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-02 IDOR Media Upload Ticket: Member B thử `POST /api/media/upload-ticket/{ticketOfMemberA}/complete`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (`ticketId` thuộc User 105 nhưng gọi bằng JWT User 106) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; `ticketId` thuộc User 105 nhưng gọi bằng JWT User 106 |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: `MediaController` lọc `TicketId == ticketId && UserId == userId` -> trả `404 Not Found`, không chiếm được file upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 37. NFR-SEC-0037 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Notification Inbox: Member A thử `PUT /api/notifications/{notifOfMemberB}/read` [NFR-SEC-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0037 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-02 IDOR Notification Inbox: Member A thử `PUT /api/notifications/{notifOfMemberB}/read` [NFR-SEC-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-02 IDOR Notification Inbox: Member A thử `PUT /api/notifications/{notifOfMemberB}/read`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (`PUT /api/notifications/888/read` với JWT Member A) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); `PUT /api/notifications/888/read` với JWT Member A |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-02 IDOR Notification Inbox: Member A thử `PUT /api/notifications/{notifOfMemberB}/read`': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 38. NFR-SEC-0038 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Notification Inbox: Member A thử `PUT /api/notifications/{notifOfMemberB}/read` [NFR-SEC-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0038 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-02 IDOR Notification Inbox: Member A thử `PUT /api/notifications/{notifOfMemberB}/read` [NFR-SEC-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-02 IDOR Notification Inbox: Member A thử `PUT /api/notifications/{notifOfMemberB}/read`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (`PUT /api/notifications/888/read` với JWT Member A) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; `PUT /api/notifications/888/read` với JWT Member A |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: `notification-service` từ chối `404/403`; trạng thái chưa đọc của Member B được bảo toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 39. NFR-SEC-0039 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Contest Winner: Member/Chef thử `PUT /api/contests/entries/4001/winner` [NFR-SEC-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0039 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Contest Winner: Member/Chef thử `PUT /api/contests/entries/4001/winner` [NFR-SEC-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-01 Privilege Escalation Contest Winner: Member/Chef thử `PUT /api/contests/entries/4001/winner`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (Gọi chọn Winner bằng JWT `MEMBER` hoặc `CHEF`) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); Gọi chọn Winner bằng JWT `MEMBER` hoặc `CHEF` |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-01 Privilege Escalation Contest Winner: Member/Chef thử `PUT /api/contests/entries/4001/winner`': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 40. NFR-SEC-0040 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Contest Winner: Member/Chef thử `PUT /api/contests/entries/4001/winner` [NFR-SEC-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0040 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Contest Winner: Member/Chef thử `PUT /api/contests/entries/4001/winner` [NFR-SEC-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-01 Privilege Escalation Contest Winner: Member/Chef thử `PUT /api/contests/entries/4001/winner`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (Gọi chọn Winner bằng JWT `MEMBER` hoặc `CHEF`) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; Gọi chọn Winner bằng JWT `MEMBER` hoặc `CHEF` |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: Trả `403 Forbidden`; cuộc thi không bị đóng và không có Winner giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 41. NFR-SEC-0041 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Admin Broadcast & Schedules: Member/Chef thử `POST /api/notifications/admin/broadcast` [NFR-SEC-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0041 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Admin Broadcast & Schedules: Member/Chef thử `POST /api/notifications/admin/broadcast` [NFR-SEC-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-01 Privilege Escalation Admin Broadcast & Schedules: Member/Chef thử `POST /api/notifications/admin/broadcast`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (Gọi broadcast bằng JWT không phải `ADMIN`) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); Gọi broadcast bằng JWT không phải `ADMIN` |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-01 Privilege Escalation Admin Broadcast & Schedules: Member/Chef thử `POST /api/notifications/admin/broadcast`': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 42. NFR-SEC-0042 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Admin Broadcast & Schedules: Member/Chef thử `POST /api/notifications/admin/broadcast` [NFR-SEC-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0042 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Admin Broadcast & Schedules: Member/Chef thử `POST /api/notifications/admin/broadcast` [NFR-SEC-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-01 Privilege Escalation Admin Broadcast & Schedules: Member/Chef thử `POST /api/notifications/admin/broadcast`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (Gọi broadcast bằng JWT không phải `ADMIN`) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; Gọi broadcast bằng JWT không phải `ADMIN` |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: Trả `403 Forbidden`; không phát sinh thông báo spam toàn hệ thống. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 43. NFR-SEC-0043 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation User Role Management: Member thử tự nâng quyền `PUT /api/users/admin/{ownId}/role` thành `ADMIN` [NFR-SEC-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0043 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation User Role Management: Member thử tự nâng quyền `PUT /api/users/admin/{ownId}/role` thành `ADMIN` [NFR-SEC-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-01 Privilege Escalation User Role Management: Member thử tự nâng quyền `PUT /api/users/admin/{ownId}/role` thành `ADMIN`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (`PUT /api/users/admin/105/role` `{role:'ADMIN'}` bằng JWT Member 105) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); `PUT /api/users/admin/105/role` `{role:'ADMIN'}` bằng JWT Member 105 |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-01 Privilege Escalation User Role Management: Member thử tự nâng quyền `PUT /api/users/admin/{ownId}/role` thành `ADMIN`': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 44. NFR-SEC-0044 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation User Role Management: Member thử tự nâng quyền `PUT /api/users/admin/{ownId}/role` thành `ADMIN` [NFR-SEC-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0044 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation User Role Management: Member thử tự nâng quyền `PUT /api/users/admin/{ownId}/role` thành `ADMIN` [NFR-SEC-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-01 Privilege Escalation User Role Management: Member thử tự nâng quyền `PUT /api/users/admin/{ownId}/role` thành `ADMIN`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (`PUT /api/users/admin/105/role` `{role:'ADMIN'}` bằng JWT Member 105) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; `PUT /api/users/admin/105/role` `{role:'ADMIN'}` bằng JWT Member 105 |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: Trả `403 Forbidden`; cột `Role` trong `JamesThewDb.Users` giữ nguyên `'MEMBER'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 45. NFR-SEC-0045 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Revenue Report: Member/Chef thử đọc `GET /api/users/admin/revenue` [NFR-SEC-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0045 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Revenue Report: Member/Chef thử đọc `GET /api/users/admin/revenue` [NFR-SEC-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-01 Privilege Escalation Revenue Report: Member/Chef thử đọc `GET /api/users/admin/revenue`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (Gọi báo cáo doanh thu bằng JWT `MEMBER` / `CHEF`) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); Gọi báo cáo doanh thu bằng JWT `MEMBER` / `CHEF` |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-01 Privilege Escalation Revenue Report: Member/Chef thử đọc `GET /api/users/admin/revenue`': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 46. NFR-SEC-0046 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Revenue Report: Member/Chef thử đọc `GET /api/users/admin/revenue` [NFR-SEC-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0046 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Revenue Report: Member/Chef thử đọc `GET /api/users/admin/revenue` [NFR-SEC-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-01 Privilege Escalation Revenue Report: Member/Chef thử đọc `GET /api/users/admin/revenue`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (Gọi báo cáo doanh thu bằng JWT `MEMBER` / `CHEF`) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; Gọi báo cáo doanh thu bằng JWT `MEMBER` / `CHEF` |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: Trả `403 Forbidden`; không rò rỉ doanh thu nền tảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 47. NFR-SEC-0047 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Feedback Moderation: Member/Chef thử `DELETE /api/feedbacks/{id}` [NFR-SEC-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0047 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-01 Privilege Escalation Feedback Moderation: Member/Chef thử `DELETE /api/feedbacks/{id}` [NFR-SEC-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-01 Privilege Escalation Feedback Moderation: Member/Chef thử `DELETE /api/feedbacks/{id}`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (Gọi xóa feedback bằng JWT `MEMBER` / `CHEF`) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); Gọi xóa feedback bằng JWT `MEMBER` / `CHEF` |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-01 Privilege Escalation Feedback Moderation: Member/Chef thử `DELETE /api/feedbacks/{id}`': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 48. NFR-SEC-0048 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Feedback Moderation: Member/Chef thử `DELETE /api/feedbacks/{id}` [NFR-SEC-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0048 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-01 Privilege Escalation Feedback Moderation: Member/Chef thử `DELETE /api/feedbacks/{id}` [NFR-SEC-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-01 Privilege Escalation Feedback Moderation: Member/Chef thử `DELETE /api/feedbacks/{id}`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (Gọi xóa feedback bằng JWT `MEMBER` / `CHEF`) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; Gọi xóa feedback bằng JWT `MEMBER` / `CHEF` |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: Trả `403 Forbidden`; chỉ `ADMIN` mới có quyền xóa kiểm duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 49. NFR-SEC-0049 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-03 Paid Content Leakage trên `GET /api/recipes/{paidId}`: Kiểm tra raw JSON trả về cho Guest [NFR-SEC-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0049 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-03 Paid Content Leakage trên `GET /api/recipes/{paidId}`: Kiểm tra raw JSON trả về cho Guest [NFR-SEC-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-03 Paid Content Leakage trên `GET /api/recipes/{paidId}`: Kiểm tra raw JSON trả về cho Guest. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (Guest gọi `GET /api/recipes/502` (`IsFree=false`)) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); Guest gọi `GET /api/recipes/502` (`IsFree=false`) |
| 8 | **Kết quả mong đợi** | Ở ranh giới Anonymous/Không có phiên VIP hợp lệ: Server trả `403` hoặc chỉ trả đúng phần cắt 30% (`IsContentTruncated=true`); 70% bí quyết và `VideoUrl` gốc tuyệt đối KHÔNG có trong JSON body. Tuyệt đối không lộ dữ liệu trả phí hay cho phép thao túng giá từ request ẩn danh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 50. NFR-SEC-0050 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-03 Paid Content Leakage trên `GET /api/recipes/{paidId}`: Kiểm tra raw JSON trả về cho Guest [NFR-SEC-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0050 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-03 Paid Content Leakage trên `GET /api/recipes/{paidId}`: Kiểm tra raw JSON trả về cho Guest [NFR-SEC-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-03 Paid Content Leakage trên `GET /api/recipes/{paidId}`: Kiểm tra raw JSON trả về cho Guest. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (Guest gọi `GET /api/recipes/502` (`IsFree=false`)) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; Guest gọi `GET /api/recipes/502` (`IsFree=false`) |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: Server trả `403` hoặc chỉ trả đúng phần cắt 30% (`IsContentTruncated=true`); 70% bí quyết và `VideoUrl` gốc tuyệt đối KHÔNG có trong JSON body. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 51. NFR-SEC-0051 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-03 Paid Content Leakage trên danh sách `GET /api/recipes` & `/api/recipes/paged` & `/api/tips` [NFR-SEC-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0051 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-03 Paid Content Leakage trên danh sách `GET /api/recipes` & `/api/recipes/paged` & `/api/tips` [NFR-SEC-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-03 Paid Content Leakage trên danh sách `GET /api/recipes` & `/api/recipes/paged` & `/api/tips`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (Guest gọi danh sách kèm `includePreviews=true` hoặc bỏ trống) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); Guest gọi danh sách kèm `includePreviews=true` hoặc bỏ trống |
| 8 | **Kết quả mong đợi** | Ở ranh giới Anonymous/Không có phiên VIP hợp lệ: Không có bản ghi `IsFree=false` nào rò rỉ toàn văn `Ingredients`/`CookingProcedure`/`Content` trong mảng JSON danh sách. Tuyệt đối không lộ dữ liệu trả phí hay cho phép thao túng giá từ request ẩn danh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 52. NFR-SEC-0052 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-03 Paid Content Leakage trên danh sách `GET /api/recipes` & `/api/recipes/paged` & `/api/tips` [NFR-SEC-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0052 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-03 Paid Content Leakage trên danh sách `GET /api/recipes` & `/api/recipes/paged` & `/api/tips` [NFR-SEC-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-03 Paid Content Leakage trên danh sách `GET /api/recipes` & `/api/recipes/paged` & `/api/tips`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (Guest gọi danh sách kèm `includePreviews=true` hoặc bỏ trống) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; Guest gọi danh sách kèm `includePreviews=true` hoặc bỏ trống |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: Không có bản ghi `IsFree=false` nào rò rỉ toàn văn `Ingredients`/`CookingProcedure`/`Content` trong mảng JSON danh sách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 53. NFR-SEC-0053 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-04 Expired Subscription Enforcement: Member có JWT còn hạn 30 phút nhưng gói VIP vừa hết hạn ở giây trước [NFR-SEC-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0053 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-AUTHZ-04 Expired Subscription Enforcement: Member có JWT còn hạn 30 phút nhưng gói VIP vừa hết hạn ở giây trước [NFR-SEC-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-AUTHZ-04 Expired Subscription Enforcement: Member có JWT còn hạn 30 phút nhưng gói VIP vừa hết hạn ở giây trước. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (Gói hết hạn (`EndDateUtc < UtcNow`), JWT cũ vẫn còn hiệu lực chữ ký) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); Gói hết hạn (`EndDateUtc < UtcNow`), JWT cũ vẫn còn hiệu lực chữ ký |
| 8 | **Kết quả mong đợi** | Khi gửi request không kèm JWT hoặc kèm JWT đã hết hạn vào mục tiêu của 'SEC-AUTHZ-04 Expired Subscription Enforcement: Member có JWT còn hạn 30 phút nhưng gói VIP vừa hết hạn ở giây trước': tầng xác thực từ chối ngay ở biên với HTTP 401 Unauthorized (Gateway gán X-User-Role='GUEST'), không chạm tới logic ghi dữ liệu bên trong. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 54. NFR-SEC-0054 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-04 Expired Subscription Enforcement: Member có JWT còn hạn 30 phút nhưng gói VIP vừa hết hạn ở giây trước [NFR-SEC-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0054 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-AUTHZ-04 Expired Subscription Enforcement: Member có JWT còn hạn 30 phút nhưng gói VIP vừa hết hạn ở giây trước [NFR-SEC-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-AUTHZ-04 Expired Subscription Enforcement: Member có JWT còn hạn 30 phút nhưng gói VIP vừa hết hạn ở giây trước. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (Gói hết hạn (`EndDateUtc < UtcNow`), JWT cũ vẫn còn hiệu lực chữ ký) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; Gói hết hạn (`EndDateUtc < UtcNow`), JWT cũ vẫn còn hiệu lực chữ ký |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: `CatalogEntitlementService` kiểm tra `EndDateUtc` thực tế ở server (không tin mù quáng claim cũ trong JWT) và khóa ngay nội dung Paid! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 55. NFR-SEC-0055 — Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-PAY-02 Server-Authoritative Pricing: Sửa payload đăng ký/gia hạn gửi `amount: 0.01` hoặc `planType: 'YEARLY', price: 1` [NFR-SEC-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0055 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Không Token / Token Hết Hạn (Anonymous Boundary)] — SEC-PAY-02 Server-Authoritative Pricing: Sửa payload đăng ký/gia hạn gửi `amount: 0.01` hoặc `planType: 'YEARLY', price: 1` [NFR-SEC-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Không Token / Token Hết Hạn (Anonymous Boundary)): SEC-PAY-02 Server-Authoritative Pricing: Sửa payload đăng ký/gia hạn gửi `amount: 0.01` hoặc `planType: 'YEARLY', price: 1`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Không Token / Token Hết Hạn (Anonymous Boundary)'.<br>2. Gửi request kiểm thử (Chèn trường giá tiền thấp giả mạo vào body checkout) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Không Token / Token Hết Hạn (Anonymous Boundary); Chèn trường giá tiền thấp giả mạo vào body checkout |
| 8 | **Kết quả mong đợi** | Ở ranh giới Anonymous/Không có phiên VIP hợp lệ: Billing/Payment service bỏ qua hoàn toàn giá từ client, luôn tính đúng `$10.00` (`MONTHLY`) hoặc `$100.00` (`YEARLY`). Tuyệt đối không lộ dữ liệu trả phí hay cho phép thao túng giá từ request ẩn danh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 56. NFR-SEC-0056 — Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-PAY-02 Server-Authoritative Pricing: Sửa payload đăng ký/gia hạn gửi `amount: 0.01` hoặc `planType: 'YEARLY', price: 1` [NFR-SEC-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0056 |
| 3 | **Tên kiểm thử** | Access Control & IDOR [Actor: Authenticated Non-Owner / Lower-Privilege Role] — SEC-PAY-02 Server-Authoritative Pricing: Sửa payload đăng ký/gia hạn gửi `amount: 0.01` hoặc `planType: 'YEARLY', price: 1` [NFR-SEC-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống leo thang đặc quyền, IDOR và rò rỉ nội dung trả phí (Actor: Authenticated Non-Owner / Lower-Privilege Role): SEC-PAY-02 Server-Authoritative Pricing: Sửa payload đăng ký/gia hạn gửi `amount: 0.01` hoặc `planType: 'YEARLY', price: 1`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên theo 'Actor: Authenticated Non-Owner / Lower-Privilege Role'.<br>2. Gửi request kiểm thử (Chèn trường giá tiền thấp giả mạo vào body checkout) qua Gateway :8000.<br>3. Kiểm tra HTTP status (401 cho Anonymous / 403-404 cho Non-Owner), body JSON và xác nhận DB/Outbox không bị biến đổi. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Authenticated Non-Owner / Lower-Privilege Role; Chèn trường giá tiền thấp giả mạo vào body checkout |
| 8 | **Kết quả mong đợi** | Với JWT đã xác thực nhưng khác chủ sở hữu hoặc thấp quyền hơn yêu cầu: Billing/Payment service bỏ qua hoàn toàn giá từ client, luôn tính đúng `$10.00` (`MONTHLY`) hoặc `$100.00` (`YEARLY`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 57. NFR-SEC-0057 — Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-02 SQL Injection trên tham số `search` của `/api/recipes` & `/api/tips` [NFR-SEC-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0057 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-02 SQL Injection trên tham số `search` của `/api/recipes` & `/api/tips` [NFR-SEC-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SEC-INP-02 SQL Injection trên tham số `search` của `/api/recipes` & `/api/tips`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`search="risotto' OR 1=1; DROP TABLE Recipes;--"`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SEC-INP-02 SQL Injection trên tham số `search` của `/api/recipes` & `/api/tips`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `search="risotto' OR 1=1; DROP TABLE Recipes;--"` |
| 8 | **Kết quả mong đợi** | EF Core LINQ tham số hóa truy vấn; trả `200` rỗng an toàn, bảng `Recipes` nguyên vẹn, không lộ lỗi SQL. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 58. NFR-SEC-0058 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-02 SQL Injection trên tham số `search` của `/api/recipes` & `/api/tips` [NFR-SEC-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0058 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-02 SQL Injection trên tham số `search` của `/api/recipes` & `/api/tips` [NFR-SEC-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SEC-INP-02 SQL Injection trên tham số `search` của `/api/recipes` & `/api/tips`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`search="risotto' OR 1=1; DROP TABLE Recipes;--"`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SEC-INP-02 SQL Injection trên tham số `search` của `/api/recipes` & `/api/tips`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `search="risotto' OR 1=1; DROP TABLE Recipes;--"` |
| 8 | **Kết quả mong đợi** | EF Core LINQ tham số hóa truy vấn; trả `200` rỗng an toàn, bảng `Recipes` nguyên vẹn, không lộ lỗi SQL. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 59. NFR-SEC-0059 — Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-02 SQL Injection trên `emailOrUsername` khi đăng nhập `/api/auth/login` [NFR-SEC-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0059 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-02 SQL Injection trên `emailOrUsername` khi đăng nhập `/api/auth/login` [NFR-SEC-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SEC-INP-02 SQL Injection trên `emailOrUsername` khi đăng nhập `/api/auth/login`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`emailOrUsername="admin' --"`, `password="x"`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SEC-INP-02 SQL Injection trên `emailOrUsername` khi đăng nhập `/api/auth/login`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `emailOrUsername="admin' --"`, `password="x"` |
| 8 | **Kết quả mong đợi** | Tham số hóa truy vấn User; trả `401 Unauthorized`, không thể bypass đăng nhập. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 60. NFR-SEC-0060 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-02 SQL Injection trên `emailOrUsername` khi đăng nhập `/api/auth/login` [NFR-SEC-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0060 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-02 SQL Injection trên `emailOrUsername` khi đăng nhập `/api/auth/login` [NFR-SEC-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SEC-INP-02 SQL Injection trên `emailOrUsername` khi đăng nhập `/api/auth/login`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`emailOrUsername="admin' --"`, `password="x"`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SEC-INP-02 SQL Injection trên `emailOrUsername` khi đăng nhập `/api/auth/login`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `emailOrUsername="admin' --"`, `password="x"` |
| 8 | **Kết quả mong đợi** | Tham số hóa truy vấn User; trả `401 Unauthorized`, không thể bypass đăng nhập. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 61. NFR-SEC-0061 — Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-02 SQL Injection trên bộ lọc/tìm kiếm thành viên Admin `/api/users/admin` [NFR-SEC-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0061 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-02 SQL Injection trên bộ lọc/tìm kiếm thành viên Admin `/api/users/admin` [NFR-SEC-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SEC-INP-02 SQL Injection trên bộ lọc/tìm kiếm thành viên Admin `/api/users/admin`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`search="' UNION SELECT PasswordHash FROM Users--"`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SEC-INP-02 SQL Injection trên bộ lọc/tìm kiếm thành viên Admin `/api/users/admin`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `search="' UNION SELECT PasswordHash FROM Users--"` |
| 8 | **Kết quả mong đợi** | Không lộ cột `PasswordHash`; chỉ tìm kiếm chuỗi literal an toàn. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 62. NFR-SEC-0062 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-02 SQL Injection trên bộ lọc/tìm kiếm thành viên Admin `/api/users/admin` [NFR-SEC-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0062 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-02 SQL Injection trên bộ lọc/tìm kiếm thành viên Admin `/api/users/admin` [NFR-SEC-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SEC-INP-02 SQL Injection trên bộ lọc/tìm kiếm thành viên Admin `/api/users/admin`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`search="' UNION SELECT PasswordHash FROM Users--"`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SEC-INP-02 SQL Injection trên bộ lọc/tìm kiếm thành viên Admin `/api/users/admin`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `search="' UNION SELECT PasswordHash FROM Users--"` |
| 8 | **Kết quả mong đợi** | Không lộ cột `PasswordHash`; chỉ tìm kiếm chuỗi literal an toàn. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 63. NFR-SEC-0063 — Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `Recipe.Title`, `Ingredients`, `CookingProcedure` [NFR-SEC-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0063 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `Recipe.Title`, `Ingredients`, `CookingProcedure` [NFR-SEC-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SEC-INP-03 Stored XSS trong `Recipe.Title`, `Ingredients`, `CookingProcedure`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`<script>window.__xss=1</script><img src=x onerror=alert(1)>`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SEC-INP-03 Stored XSS trong `Recipe.Title`, `Ingredients`, `CookingProcedure`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `<script>window.__xss=1</script><img src=x onerror=alert(1)>` |
| 8 | **Kết quả mong đợi** | React escape hoàn toàn khi render trên `/recipes`, `/recipes/:id`, `/admin`; `window.__xss` luôn `undefined`. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 64. NFR-SEC-0064 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `Recipe.Title`, `Ingredients`, `CookingProcedure` [NFR-SEC-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0064 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `Recipe.Title`, `Ingredients`, `CookingProcedure` [NFR-SEC-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SEC-INP-03 Stored XSS trong `Recipe.Title`, `Ingredients`, `CookingProcedure`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`<script>window.__xss=1</script><img src=x onerror=alert(1)>`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SEC-INP-03 Stored XSS trong `Recipe.Title`, `Ingredients`, `CookingProcedure`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `<script>window.__xss=1</script><img src=x onerror=alert(1)>` |
| 8 | **Kết quả mong đợi** | React escape hoàn toàn khi render trên `/recipes`, `/recipes/:id`, `/admin`; `window.__xss` luôn `undefined`. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 65. NFR-SEC-0065 — Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `Tip.Title` và `Tip.Content` (hiển thị trong Modal `/tips`) [NFR-SEC-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0065 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `Tip.Title` và `Tip.Content` (hiển thị trong Modal `/tips`) [NFR-SEC-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SEC-INP-03 Stored XSS trong `Tip.Title` và `Tip.Content` (hiển thị trong Modal `/tips`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`<svg/onload=alert('tip-xss')>`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SEC-INP-03 Stored XSS trong `Tip.Title` và `Tip.Content` (hiển thị trong Modal `/tips`)' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `<svg/onload=alert('tip-xss')>` |
| 8 | **Kết quả mong đợi** | Hiển thị dạng text thuần trong thẻ và modal, không thực thi mã. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 66. NFR-SEC-0066 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `Tip.Title` và `Tip.Content` (hiển thị trong Modal `/tips`) [NFR-SEC-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0066 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `Tip.Title` và `Tip.Content` (hiển thị trong Modal `/tips`) [NFR-SEC-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SEC-INP-03 Stored XSS trong `Tip.Title` và `Tip.Content` (hiển thị trong Modal `/tips`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`<svg/onload=alert('tip-xss')>`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SEC-INP-03 Stored XSS trong `Tip.Title` và `Tip.Content` (hiển thị trong Modal `/tips`)' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `<svg/onload=alert('tip-xss')>` |
| 8 | **Kết quả mong đợi** | Hiển thị dạng text thuần trong thẻ và modal, không thực thi mã. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 67. NFR-SEC-0067 — Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `ContestEntry` (`guestName`, `title`, `ingredients`) và `Announcement` [NFR-SEC-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0067 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `ContestEntry` (`guestName`, `title`, `ingredients`) và `Announcement` [NFR-SEC-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SEC-INP-03 Stored XSS trong `ContestEntry` (`guestName`, `title`, `ingredients`) và `Announcement`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`guestName="<iframe src=javascript:alert(1)>"`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SEC-INP-03 Stored XSS trong `ContestEntry` (`guestName`, `title`, `ingredients`) và `Announcement`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `guestName="<iframe src=javascript:alert(1)>"` |
| 8 | **Kết quả mong đợi** | Bảng bình chọn, Podium và Citation Modal đều escape an toàn. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 68. NFR-SEC-0068 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `ContestEntry` (`guestName`, `title`, `ingredients`) và `Announcement` [NFR-SEC-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0068 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `ContestEntry` (`guestName`, `title`, `ingredients`) và `Announcement` [NFR-SEC-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SEC-INP-03 Stored XSS trong `ContestEntry` (`guestName`, `title`, `ingredients`) và `Announcement`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`guestName="<iframe src=javascript:alert(1)>"`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SEC-INP-03 Stored XSS trong `ContestEntry` (`guestName`, `title`, `ingredients`) và `Announcement`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `guestName="<iframe src=javascript:alert(1)>"` |
| 8 | **Kết quả mong đợi** | Bảng bình chọn, Podium và Citation Modal đều escape an toàn. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 69. NFR-SEC-0069 — Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `Feedback` / `RecipeComment` và `Notification` broadcast [NFR-SEC-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0069 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-03 Stored XSS trong `Feedback` / `RecipeComment` và `Notification` broadcast [NFR-SEC-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SEC-INP-03 Stored XSS trong `Feedback` / `RecipeComment` và `Notification` broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`comment="<a href='javascript:alert(1)'>Click</a>"`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SEC-INP-03 Stored XSS trong `Feedback` / `RecipeComment` và `Notification` broadcast' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `comment="<a href='javascript:alert(1)'>Click</a>"` |
| 8 | **Kết quả mong đợi** | Không tạo thẻ HTML sống từ bình luận người dùng; `dangerouslySetInnerHTML` không được sử dụng. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 70. NFR-SEC-0070 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `Feedback` / `RecipeComment` và `Notification` broadcast [NFR-SEC-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0070 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-03 Stored XSS trong `Feedback` / `RecipeComment` và `Notification` broadcast [NFR-SEC-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SEC-INP-03 Stored XSS trong `Feedback` / `RecipeComment` và `Notification` broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`comment="<a href='javascript:alert(1)'>Click</a>"`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SEC-INP-03 Stored XSS trong `Feedback` / `RecipeComment` và `Notification` broadcast' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `comment="<a href='javascript:alert(1)'>Click</a>"` |
| 8 | **Kết quả mong đợi** | Không tạo thẻ HTML sống từ bình luận người dùng; `dangerouslySetInnerHTML` không được sử dụng. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 71. NFR-SEC-0071 — Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn URL `javascript:alert(document.cookie)` trong `videoUrl` & `imageUrl` [NFR-SEC-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0071 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn URL `javascript:alert(document.cookie)` trong `videoUrl` & `imageUrl` [NFR-SEC-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SafeUrl Protection: Chặn URL `javascript:alert(document.cookie)` trong `videoUrl` & `imageUrl`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`videoUrl='javascript:alert(document.cookie)'`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SafeUrl Protection: Chặn URL `javascript:alert(document.cookie)` trong `videoUrl` & `imageUrl`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `videoUrl='javascript:alert(document.cookie)'` |
| 8 | **Kết quả mong đợi** | `SafeUrlAttribute` ở backend trả `400`; `getSafeHttpsUrl`/`getVideoEmbed` ở frontend trả `null`. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 72. NFR-SEC-0072 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn URL `javascript:alert(document.cookie)` trong `videoUrl` & `imageUrl` [NFR-SEC-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0072 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn URL `javascript:alert(document.cookie)` trong `videoUrl` & `imageUrl` [NFR-SEC-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SafeUrl Protection: Chặn URL `javascript:alert(document.cookie)` trong `videoUrl` & `imageUrl`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`videoUrl='javascript:alert(document.cookie)'`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SafeUrl Protection: Chặn URL `javascript:alert(document.cookie)` trong `videoUrl` & `imageUrl`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `videoUrl='javascript:alert(document.cookie)'` |
| 8 | **Kết quả mong đợi** | `SafeUrlAttribute` ở backend trả `400`; `getSafeHttpsUrl`/`getVideoEmbed` ở frontend trả `null`. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 73. NFR-SEC-0073 — Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn giao thức `data:text/html;base64,...` trong `imageUrl`, `thumbnailUrl`, `videoUrl` [NFR-SEC-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0073 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn giao thức `data:text/html;base64,...` trong `imageUrl`, `thumbnailUrl`, `videoUrl` [NFR-SEC-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SafeUrl Protection: Chặn giao thức `data:text/html;base64,...` trong `imageUrl`, `thumbnailUrl`, `videoUrl`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`imageUrl='data:text/html,<script>alert(1)</script>'`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SafeUrl Protection: Chặn giao thức `data:text/html;base64,...` trong `imageUrl`, `thumbnailUrl`, `videoUrl`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `imageUrl='data:text/html,<script>alert(1)</script>'` |
| 8 | **Kết quả mong đợi** | Bị từ chối ở cả validation backend lẫn helper frontend. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 74. NFR-SEC-0074 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn giao thức `data:text/html;base64,...` trong `imageUrl`, `thumbnailUrl`, `videoUrl` [NFR-SEC-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0074 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn giao thức `data:text/html;base64,...` trong `imageUrl`, `thumbnailUrl`, `videoUrl` [NFR-SEC-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SafeUrl Protection: Chặn giao thức `data:text/html;base64,...` trong `imageUrl`, `thumbnailUrl`, `videoUrl`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`imageUrl='data:text/html,<script>alert(1)</script>'`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SafeUrl Protection: Chặn giao thức `data:text/html;base64,...` trong `imageUrl`, `thumbnailUrl`, `videoUrl`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `imageUrl='data:text/html,<script>alert(1)</script>'` |
| 8 | **Kết quả mong đợi** | Bị từ chối ở cả validation backend lẫn helper frontend. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 75. NFR-SEC-0075 — Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn giao thức không mã hóa `http://` (Mixed Content / MITM) [NFR-SEC-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0075 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn giao thức không mã hóa `http://` (Mixed Content / MITM) [NFR-SEC-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SafeUrl Protection: Chặn giao thức không mã hóa `http://` (Mixed Content / MITM). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`imageUrl='http://insecure.example.com/photo.jpg'`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SafeUrl Protection: Chặn giao thức không mã hóa `http://` (Mixed Content / MITM)' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `imageUrl='http://insecure.example.com/photo.jpg'` |
| 8 | **Kết quả mong đợi** | Chỉ chấp nhận `https:` hoặc đường dẫn upload nội bộ được phép (`/uploads/`, `/api/upload/`). Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 76. NFR-SEC-0076 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn giao thức không mã hóa `http://` (Mixed Content / MITM) [NFR-SEC-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0076 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn giao thức không mã hóa `http://` (Mixed Content / MITM) [NFR-SEC-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SafeUrl Protection: Chặn giao thức không mã hóa `http://` (Mixed Content / MITM). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`imageUrl='http://insecure.example.com/photo.jpg'`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SafeUrl Protection: Chặn giao thức không mã hóa `http://` (Mixed Content / MITM)' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `imageUrl='http://insecure.example.com/photo.jpg'` |
| 8 | **Kết quả mong đợi** | Chỉ chấp nhận `https:` hoặc đường dẫn upload nội bộ được phép (`/uploads/`, `/api/upload/`). Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 77. NFR-SEC-0077 — Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn URL chứa thông tin xác thực nhúng `https://user:pass@evil.com/img.jpg` [NFR-SEC-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0077 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Protection: Chặn URL chứa thông tin xác thực nhúng `https://user:pass@evil.com/img.jpg` [NFR-SEC-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SafeUrl Protection: Chặn URL chứa thông tin xác thực nhúng `https://user:pass@evil.com/img.jpg`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`uri.UserInfo` khác rỗng) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SafeUrl Protection: Chặn URL chứa thông tin xác thực nhúng `https://user:pass@evil.com/img.jpg`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `uri.UserInfo` khác rỗng |
| 8 | **Kết quả mong đợi** | Cả `SafeUrlAttribute.cs` L39 và `safeUrl.js` L9 đều từ chối URL chứa `username`/`password`. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 78. NFR-SEC-0078 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn URL chứa thông tin xác thực nhúng `https://user:pass@evil.com/img.jpg` [NFR-SEC-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0078 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Protection: Chặn URL chứa thông tin xác thực nhúng `https://user:pass@evil.com/img.jpg` [NFR-SEC-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SafeUrl Protection: Chặn URL chứa thông tin xác thực nhúng `https://user:pass@evil.com/img.jpg`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`uri.UserInfo` khác rỗng) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SafeUrl Protection: Chặn URL chứa thông tin xác thực nhúng `https://user:pass@evil.com/img.jpg`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `uri.UserInfo` khác rỗng |
| 8 | **Kết quả mong đợi** | Cả `SafeUrlAttribute.cs` L39 và `safeUrl.js` L9 đều từ chối URL chứa `username`/`password`. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 79. NFR-SEC-0079 — Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Path Traversal: Chặn `/uploads/../../appsettings.json` và `/api/upload/..\secrets` [NFR-SEC-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0079 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeUrl Path Traversal: Chặn `/uploads/../../appsettings.json` và `/api/upload/..\secrets` [NFR-SEC-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SafeUrl Path Traversal: Chặn `/uploads/../../appsettings.json` và `/api/upload/..\secrets`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Chứa đoạn `..` hoặc dấu gạch chéo ngược `\`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SafeUrl Path Traversal: Chặn `/uploads/../../appsettings.json` và `/api/upload/..\secrets`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; Chứa đoạn `..` hoặc dấu gạch chéo ngược `\` |
| 8 | **Kết quả mong đợi** | `IsAllowedLocalUploadPath` và `getSafeMediaUrl` trả false/null, chặn đứng leo thư mục. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 80. NFR-SEC-0080 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Path Traversal: Chặn `/uploads/../../appsettings.json` và `/api/upload/..\secrets` [NFR-SEC-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0080 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeUrl Path Traversal: Chặn `/uploads/../../appsettings.json` và `/api/upload/..\secrets` [NFR-SEC-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SafeUrl Path Traversal: Chặn `/uploads/../../appsettings.json` và `/api/upload/..\secrets`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Chứa đoạn `..` hoặc dấu gạch chéo ngược `\`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SafeUrl Path Traversal: Chặn `/uploads/../../appsettings.json` và `/api/upload/..\secrets`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; Chứa đoạn `..` hoặc dấu gạch chéo ngược `\` |
| 8 | **Kết quả mong đợi** | `IsAllowedLocalUploadPath` và `getSafeMediaUrl` trả false/null, chặn đứng leo thư mục. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 81. NFR-SEC-0081 — Input & Injection [Tầng API Backend qua YARP Gateway] — SafeInternalPath Open Redirect: Chặn `//evil.com`, `https://evil.com`, `/\evil.com` và ký tự điều khiển CRLF `\r\n` [NFR-SEC-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0081 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SafeInternalPath Open Redirect: Chặn `//evil.com`, `https://evil.com`, `/\evil.com` và ký tự điều khiển CRLF `\r\n` [NFR-SEC-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SafeInternalPath Open Redirect: Chặn `//evil.com`, `https://evil.com`, `/\evil.com` và ký tự điều khiển CRLF `\r\n`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`actionUrl` trong thông báo và `returnLocation` đăng nhập) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SafeInternalPath Open Redirect: Chặn `//evil.com`, `https://evil.com`, `/\evil.com` và ký tự điều khiển CRLF `\r\n`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; `actionUrl` trong thông báo và `returnLocation` đăng nhập |
| 8 | **Kết quả mong đợi** | `SafeInternalPathAttribute` và `getSafeInternalPath` từ chối mọi đường dẫn thoát khỏi origin nội bộ. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 82. NFR-SEC-0082 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeInternalPath Open Redirect: Chặn `//evil.com`, `https://evil.com`, `/\evil.com` và ký tự điều khiển CRLF `\r\n` [NFR-SEC-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0082 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SafeInternalPath Open Redirect: Chặn `//evil.com`, `https://evil.com`, `/\evil.com` và ký tự điều khiển CRLF `\r\n` [NFR-SEC-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SafeInternalPath Open Redirect: Chặn `//evil.com`, `https://evil.com`, `/\evil.com` và ký tự điều khiển CRLF `\r\n`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (`actionUrl` trong thông báo và `returnLocation` đăng nhập) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SafeInternalPath Open Redirect: Chặn `//evil.com`, `https://evil.com`, `/\evil.com` và ký tự điều khiển CRLF `\r\n`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; `actionUrl` trong thông báo và `returnLocation` đăng nhập |
| 8 | **Kết quả mong đợi** | `SafeInternalPathAttribute` và `getSafeInternalPath` từ chối mọi đường dẫn thoát khỏi origin nội bộ. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 83. NFR-SEC-0083 — Input & Injection [Tầng API Backend qua YARP Gateway] — Video Embed Domain Spoofing: Chặn tên miền giả mạo `https://youtube.com.attacker.test/watch?v=dQw4w9WgXcQ` [NFR-SEC-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0083 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — Video Embed Domain Spoofing: Chặn tên miền giả mạo `https://youtube.com.attacker.test/watch?v=dQw4w9WgXcQ` [NFR-SEC-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': Video Embed Domain Spoofing: Chặn tên miền giả mạo `https://youtube.com.attacker.test/watch?v=dQw4w9WgXcQ`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Hostname kết thúc bằng domain kẻ tấn công) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'Video Embed Domain Spoofing: Chặn tên miền giả mạo `https://youtube.com.attacker.test/watch?v=dQw4w9WgXcQ`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; Hostname kết thúc bằng domain kẻ tấn công |
| 8 | **Kết quả mong đợi** | `recipeVideo.js` so khớp chính xác `host === 'youtube.com'` nên trả `null`, không nhúng iframe độc hại. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 84. NFR-SEC-0084 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Video Embed Domain Spoofing: Chặn tên miền giả mạo `https://youtube.com.attacker.test/watch?v=dQw4w9WgXcQ` [NFR-SEC-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0084 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Video Embed Domain Spoofing: Chặn tên miền giả mạo `https://youtube.com.attacker.test/watch?v=dQw4w9WgXcQ` [NFR-SEC-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': Video Embed Domain Spoofing: Chặn tên miền giả mạo `https://youtube.com.attacker.test/watch?v=dQw4w9WgXcQ`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Hostname kết thúc bằng domain kẻ tấn công) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'Video Embed Domain Spoofing: Chặn tên miền giả mạo `https://youtube.com.attacker.test/watch?v=dQw4w9WgXcQ`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; Hostname kết thúc bằng domain kẻ tấn công |
| 8 | **Kết quả mong đợi** | `recipeVideo.js` so khớp chính xác `host === 'youtube.com'` nên trả `null`, không nhúng iframe độc hại. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 85. NFR-SEC-0085 — Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-04 File Upload Whitelist: Từ chối tệp thực thi / script giả danh ảnh (`.svg` chứa JS, `.html`, `.exe`, `.php`, `.aspx`) [NFR-SEC-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0085 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-04 File Upload Whitelist: Từ chối tệp thực thi / script giả danh ảnh (`.svg` chứa JS, `.html`, `.exe`, `.php`, `.aspx`) [NFR-SEC-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SEC-INP-04 File Upload Whitelist: Từ chối tệp thực thi / script giả danh ảnh (`.svg` chứa JS, `.html`, `.exe`, `.php`, `.aspx`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Upload `exploit.svg` (`image/svg+xml`) hoặc `shell.aspx`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SEC-INP-04 File Upload Whitelist: Từ chối tệp thực thi / script giả danh ảnh (`.svg` chứa JS, `.html`, `.exe`, `.php`, `.aspx`)' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; Upload `exploit.svg` (`image/svg+xml`) hoặc `shell.aspx` |
| 8 | **Kết quả mong đợi** | Cả `mediaUpload.js`, `MediaController` và `FileUploadService` đều từ chối định dạng ngoài danh sách cho phép (`jpeg`, `png`, `webp` / video chuẩn). Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 86. NFR-SEC-0086 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-04 File Upload Whitelist: Từ chối tệp thực thi / script giả danh ảnh (`.svg` chứa JS, `.html`, `.exe`, `.php`, `.aspx`) [NFR-SEC-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0086 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-04 File Upload Whitelist: Từ chối tệp thực thi / script giả danh ảnh (`.svg` chứa JS, `.html`, `.exe`, `.php`, `.aspx`) [NFR-SEC-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SEC-INP-04 File Upload Whitelist: Từ chối tệp thực thi / script giả danh ảnh (`.svg` chứa JS, `.html`, `.exe`, `.php`, `.aspx`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Upload `exploit.svg` (`image/svg+xml`) hoặc `shell.aspx`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SEC-INP-04 File Upload Whitelist: Từ chối tệp thực thi / script giả danh ảnh (`.svg` chứa JS, `.html`, `.exe`, `.php`, `.aspx`)' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; Upload `exploit.svg` (`image/svg+xml`) hoặc `shell.aspx` |
| 8 | **Kết quả mong đợi** | Cả `mediaUpload.js`, `MediaController` và `FileUploadService` đều từ chối định dạng ngoài danh sách cho phép (`jpeg`, `png`, `webp` / video chuẩn). Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 87. NFR-SEC-0087 — Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-04 Kiểm toán Giới hạn Kích thước Upload: Đối chiếu SRS `<= 2 MB` cho ảnh vs cấu hình `mediaUpload.js` `100 MB` và `MediaController` [NFR-SEC-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0087 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — SEC-INP-04 Kiểm toán Giới hạn Kích thước Upload: Đối chiếu SRS `<= 2 MB` cho ảnh vs cấu hình `mediaUpload.js` `100 MB` và `MediaController` [NFR-SEC-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': SEC-INP-04 Kiểm toán Giới hạn Kích thước Upload: Đối chiếu SRS `<= 2 MB` cho ảnh vs cấu hình `mediaUpload.js` `100 MB` và `MediaController`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Upload ảnh 3 MB và tệp > 100 MB) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'SEC-INP-04 Kiểm toán Giới hạn Kích thước Upload: Đối chiếu SRS `<= 2 MB` cho ảnh vs cấu hình `mediaUpload.js` `100 MB` và `MediaController`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; Upload ảnh 3 MB và tệp > 100 MB |
| 8 | **Kết quả mong đợi** | Tệp > 100 MB bị chặn cứng ở client & server; ghi nhận biên kiến trúc: `mediaUpload.js` dùng chung ngưỡng `100 MB` cho cả image/video trong khi SRS `SEC-INP-04` quy định ảnh `<= 2 MB`. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 88. NFR-SEC-0088 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-04 Kiểm toán Giới hạn Kích thước Upload: Đối chiếu SRS `<= 2 MB` cho ảnh vs cấu hình `mediaUpload.js` `100 MB` và `MediaController` [NFR-SEC-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0088 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — SEC-INP-04 Kiểm toán Giới hạn Kích thước Upload: Đối chiếu SRS `<= 2 MB` cho ảnh vs cấu hình `mediaUpload.js` `100 MB` và `MediaController` [NFR-SEC-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': SEC-INP-04 Kiểm toán Giới hạn Kích thước Upload: Đối chiếu SRS `<= 2 MB` cho ảnh vs cấu hình `mediaUpload.js` `100 MB` và `MediaController`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Upload ảnh 3 MB và tệp > 100 MB) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'SEC-INP-04 Kiểm toán Giới hạn Kích thước Upload: Đối chiếu SRS `<= 2 MB` cho ảnh vs cấu hình `mediaUpload.js` `100 MB` và `MediaController`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; Upload ảnh 3 MB và tệp > 100 MB |
| 8 | **Kết quả mong đợi** | Tệp > 100 MB bị chặn cứng ở client & server; ghi nhận biên kiến trúc: `mediaUpload.js` dùng chung ngưỡng `100 MB` cho cả image/video trong khi SRS `SEC-INP-04` quy định ảnh `<= 2 MB`. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 89. NFR-SEC-0089 — Input & Injection [Tầng API Backend qua YARP Gateway] — Cloudinary Signature Tampering & SSRF trên `CompleteUpload`: Chặn `publicId` hoặc `version`/`signature` bị chỉnh sửa [NFR-SEC-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0089 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — Cloudinary Signature Tampering & SSRF trên `CompleteUpload`: Chặn `publicId` hoặc `version`/`signature` bị chỉnh sửa [NFR-SEC-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': Cloudinary Signature Tampering & SSRF trên `CompleteUpload`: Chặn `publicId` hoặc `version`/`signature` bị chỉnh sửa. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Gửi `signature` giả vào `POST /api/media/upload-ticket/{id}/complete`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'Cloudinary Signature Tampering & SSRF trên `CompleteUpload`: Chặn `publicId` hoặc `version`/`signature` bị chỉnh sửa' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; Gửi `signature` giả vào `POST /api/media/upload-ticket/{id}/complete` |
| 8 | **Kết quả mong đợi** | `CloudinaryUploadProvider.VerifyUpload` kiểm tra HMAC SHA1/SHA256 với `ApiSecret` trên server và từ chối `400`. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 90. NFR-SEC-0090 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Cloudinary Signature Tampering & SSRF trên `CompleteUpload`: Chặn `publicId` hoặc `version`/`signature` bị chỉnh sửa [NFR-SEC-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0090 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Cloudinary Signature Tampering & SSRF trên `CompleteUpload`: Chặn `publicId` hoặc `version`/`signature` bị chỉnh sửa [NFR-SEC-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': Cloudinary Signature Tampering & SSRF trên `CompleteUpload`: Chặn `publicId` hoặc `version`/`signature` bị chỉnh sửa. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Gửi `signature` giả vào `POST /api/media/upload-ticket/{id}/complete`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'Cloudinary Signature Tampering & SSRF trên `CompleteUpload`: Chặn `publicId` hoặc `version`/`signature` bị chỉnh sửa' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; Gửi `signature` giả vào `POST /api/media/upload-ticket/{id}/complete` |
| 8 | **Kết quả mong đợi** | `CloudinaryUploadProvider.VerifyUpload` kiểm tra HMAC SHA1/SHA256 với `ApiSecret` trên server và từ chối `400`. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 91. NFR-SEC-0091 — Input & Injection [Tầng API Backend qua YARP Gateway] — Browser Credential Isolation khi upload thẳng lên đám mây: `fetch(ticket.uploadUrl, { credentials: 'omit' })` [NFR-SEC-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0091 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — Browser Credential Isolation khi upload thẳng lên đám mây: `fetch(ticket.uploadUrl, { credentials: 'omit' })` [NFR-SEC-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': Browser Credential Isolation khi upload thẳng lên đám mây: `fetch(ticket.uploadUrl, { credentials: 'omit' })`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Bắt request upload sang Cloudinary trên trình duyệt) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'Browser Credential Isolation khi upload thẳng lên đám mây: `fetch(ticket.uploadUrl, { credentials: 'omit' })`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; Bắt request upload sang Cloudinary trên trình duyệt |
| 8 | **Kết quả mong đợi** | Cookie `refreshToken` và header `Authorization` nội bộ KHÔNG bao giờ bị đính kèm sang domain bên thứ 3. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 92. NFR-SEC-0092 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Browser Credential Isolation khi upload thẳng lên đám mây: `fetch(ticket.uploadUrl, { credentials: 'omit' })` [NFR-SEC-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0092 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Browser Credential Isolation khi upload thẳng lên đám mây: `fetch(ticket.uploadUrl, { credentials: 'omit' })` [NFR-SEC-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': Browser Credential Isolation khi upload thẳng lên đám mây: `fetch(ticket.uploadUrl, { credentials: 'omit' })`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Bắt request upload sang Cloudinary trên trình duyệt) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'Browser Credential Isolation khi upload thẳng lên đám mây: `fetch(ticket.uploadUrl, { credentials: 'omit' })`' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; Bắt request upload sang Cloudinary trên trình duyệt |
| 8 | **Kết quả mong đợi** | Cookie `refreshToken` và header `Authorization` nội bộ KHÔNG bao giờ bị đính kèm sang domain bên thứ 3. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 93. NFR-SEC-0093 — Input & Injection [Tầng API Backend qua YARP Gateway] — JSON Deserialization Bomb / Deeply Nested JSON (128 cấp lồng nhau) gửi tới Gateway và các API POST [NFR-SEC-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0093 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — JSON Deserialization Bomb / Deeply Nested JSON (128 cấp lồng nhau) gửi tới Gateway và các API POST [NFR-SEC-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': JSON Deserialization Bomb / Deeply Nested JSON (128 cấp lồng nhau) gửi tới Gateway và các API POST. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Body JSON lồng sâu > 64 cấp (`System.Text.Json` `MaxDepth` mặc định 64)) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'JSON Deserialization Bomb / Deeply Nested JSON (128 cấp lồng nhau) gửi tới Gateway và các API POST' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; Body JSON lồng sâu > 64 cấp (`System.Text.Json` `MaxDepth` mặc định 64) |
| 8 | **Kết quả mong đợi** | ASP.NET Core từ chối `400 Bad Request` ngay ở tầng model binding mà không gây tràn ngăn xếp `StackOverflowException`. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 94. NFR-SEC-0094 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — JSON Deserialization Bomb / Deeply Nested JSON (128 cấp lồng nhau) gửi tới Gateway và các API POST [NFR-SEC-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0094 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — JSON Deserialization Bomb / Deeply Nested JSON (128 cấp lồng nhau) gửi tới Gateway và các API POST [NFR-SEC-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': JSON Deserialization Bomb / Deeply Nested JSON (128 cấp lồng nhau) gửi tới Gateway và các API POST. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Body JSON lồng sâu > 64 cấp (`System.Text.Json` `MaxDepth` mặc định 64)) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'JSON Deserialization Bomb / Deeply Nested JSON (128 cấp lồng nhau) gửi tới Gateway và các API POST' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; Body JSON lồng sâu > 64 cấp (`System.Text.Json` `MaxDepth` mặc định 64) |
| 8 | **Kết quả mong đợi** | ASP.NET Core từ chối `400 Bad Request` ngay ở tầng model binding mà không gây tràn ngăn xếp `StackOverflowException`. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 95. NFR-SEC-0095 — Input & Injection [Tầng API Backend qua YARP Gateway] — HTTP Verb Tampering & Content-Type Enforcement (`text/plain` gửi vào endpoint JSON để né CORS preflight) [NFR-SEC-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0095 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — HTTP Verb Tampering & Content-Type Enforcement (`text/plain` gửi vào endpoint JSON để né CORS preflight) [NFR-SEC-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': HTTP Verb Tampering & Content-Type Enforcement (`text/plain` gửi vào endpoint JSON để né CORS preflight). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (POST `/api/auth/register` với `Content-Type: text/plain` từ cross-origin) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'HTTP Verb Tampering & Content-Type Enforcement (`text/plain` gửi vào endpoint JSON để né CORS preflight)' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; POST `/api/auth/register` với `Content-Type: text/plain` từ cross-origin |
| 8 | **Kết quả mong đợi** | ASP.NET Core trả `415 Unsupported Media Type`; không thực thi action khi sai `Content-Type`. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 96. NFR-SEC-0096 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — HTTP Verb Tampering & Content-Type Enforcement (`text/plain` gửi vào endpoint JSON để né CORS preflight) [NFR-SEC-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0096 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — HTTP Verb Tampering & Content-Type Enforcement (`text/plain` gửi vào endpoint JSON để né CORS preflight) [NFR-SEC-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': HTTP Verb Tampering & Content-Type Enforcement (`text/plain` gửi vào endpoint JSON để né CORS preflight). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (POST `/api/auth/register` với `Content-Type: text/plain` từ cross-origin) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'HTTP Verb Tampering & Content-Type Enforcement (`text/plain` gửi vào endpoint JSON để né CORS preflight)' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; POST `/api/auth/register` với `Content-Type: text/plain` từ cross-origin |
| 8 | **Kết quả mong đợi** | ASP.NET Core trả `415 Unsupported Media Type`; không thực thi action khi sai `Content-Type`. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 97. NFR-SEC-0097 — Input & Injection [Tầng API Backend qua YARP Gateway] — Unicode Null-Byte (`\u0000`) & Overlong Input (50.000 ký tự) trong các trường DTO [NFR-SEC-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0097 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng API Backend qua YARP Gateway] — Unicode Null-Byte (`\u0000`) & Overlong Input (50.000 ký tự) trong các trường DTO [NFR-SEC-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng API Backend qua YARP Gateway': Unicode Null-Byte (`\u0000`) & Overlong Input (50.000 ký tự) trong các trường DTO. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Chèn `\u0000` và chuỗi 50KB vào `fullName`, `title`, `comment`) vào 'Tầng API Backend qua YARP Gateway'.<br>2. Thực thi bài kiểm tra 'Unicode Null-Byte (`\u0000`) & Overlong Input (50.000 ký tự) trong các trường DTO' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng API Backend qua YARP Gateway'; Chèn `\u0000` và chuỗi 50KB vào `fullName`, `title`, `comment` |
| 8 | **Kết quả mong đợi** | DataAnnotations `[MaxLength]` / `[StringLength]` chặn `400 Bad Request` an toàn, không làm treo worker hay cắt chuỗi sai. Ở tầng HTTP API & Database qua Gateway (:8000): bộ lọc validation/model-binding/LINQ xử lý chuẩn hợp đồng HTTP (200 rỗng an toàn hoặc 400/401/415), không làm hỏng schema SQL hay lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 98. NFR-SEC-0098 — Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Unicode Null-Byte (`\u0000`) & Overlong Input (50.000 ký tự) trong các trường DTO [NFR-SEC-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0098 |
| 3 | **Tên kiểm thử** | Input & Injection [Tầng Trình duyệt UI & End-to-End Render] — Unicode Null-Byte (`\u0000`) & Overlong Input (50.000 ký tự) trong các trường DTO [NFR-SEC-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử chống Injection, XSS, Open Redirect và Upload độc hại ở 'Tầng Trình duyệt UI & End-to-End Render': Unicode Null-Byte (`\u0000`) & Overlong Input (50.000 ký tự) trong các trường DTO. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Đưa payload sentinel (Chèn `\u0000` và chuỗi 50KB vào `fullName`, `title`, `comment`) vào 'Tầng Trình duyệt UI & End-to-End Render'.<br>2. Thực thi bài kiểm tra 'Unicode Null-Byte (`\u0000`) & Overlong Input (50.000 ký tự) trong các trường DTO' và quan sát HTTP, DOM, validation message cùng log server.<br>3. Đảm bảo không thực thi mã, không rò rỉ dữ liệu và không ghi bẩn DB. |
| 7 | **Dữ liệu để kiểm thử** | layer='Tầng Trình duyệt UI & End-to-End Render'; Chèn `\u0000` và chuỗi 50KB vào `fullName`, `title`, `comment` |
| 8 | **Kết quả mong đợi** | DataAnnotations `[MaxLength]` / `[StringLength]` chặn `400 Bad Request` an toàn, không làm treo worker hay cắt chuỗi sai. Ở tầng giao diện trình duyệt React SPA: helper client (safeUrl/recipeVideo/React text escaping) vô hiệu hóa hoàn toàn vector độc hại, window.__xss === undefined và không chuyển hướng ra domain lạ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 99. NFR-SEC-0099 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb` [NFR-SEC-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0099 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb` [NFR-SEC-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb`' (Thực hiện 5 giao dịch đăng ký & gia hạn -> quét toàn bộ bảng SQL) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Thực hiện 5 giao dịch đăng ký & gia hạn -> quét toàn bộ bảng SQL |
| 8 | **Kết quả mong đợi** | Chỉ lưu `CardLast4` (4 số cuối) và mã tham chiếu giao dịch; 0 bản ghi chứa PAN 16 số hay CVV. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 100. NFR-SEC-0100 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb` [NFR-SEC-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0100 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb` [NFR-SEC-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb`' (Thực hiện 5 giao dịch đăng ký & gia hạn -> quét toàn bộ bảng SQL) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Thực hiện 5 giao dịch đăng ký & gia hạn -> quét toàn bộ bảng SQL |
| 8 | **Kết quả mong đợi** | Chỉ lưu `CardLast4` (4 số cuối) và mã tham chiếu giao dịch; 0 bản ghi chứa PAN 16 số hay CVV. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 101. NFR-SEC-0101 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb` [NFR-SEC-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0101 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb` [NFR-SEC-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PAY-01 PCI-DSS Database Audit: Không lưu PAN đầy đủ hay CVV trong `JamesThewPaymentDb`, `JamesThewBillingDb`, `JamesThewDb`' (Thực hiện 5 giao dịch đăng ký & gia hạn -> quét toàn bộ bảng SQL) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Thực hiện 5 giao dịch đăng ký & gia hạn -> quét toàn bộ bảng SQL |
| 8 | **Kết quả mong đợi** | Chỉ lưu `CardLast4` (4 số cuối) và mã tham chiếu giao dịch; 0 bản ghi chứa PAN 16 số hay CVV. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 102. NFR-SEC-0102 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads [NFR-SEC-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0102 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads [NFR-SEC-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads' (Quét stdout/stderr của cả 10 container .NET/Gateway và payload trong các bảng `*OutboxMessages`) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Quét stdout/stderr của cả 10 container .NET/Gateway và payload trong các bảng `*OutboxMessages` |
| 8 | **Kết quả mong đợi** | 0 dòng log hay message sự kiện chứa thông tin thẻ hoặc bí mật hệ thống. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 103. NFR-SEC-0103 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads [NFR-SEC-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0103 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads [NFR-SEC-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads' (Quét stdout/stderr của cả 10 container .NET/Gateway và payload trong các bảng `*OutboxMessages`) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Quét stdout/stderr của cả 10 container .NET/Gateway và payload trong các bảng `*OutboxMessages` |
| 8 | **Kết quả mong đợi** | 0 dòng log hay message sự kiện chứa thông tin thẻ hoặc bí mật hệ thống. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 104. NFR-SEC-0104 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads [NFR-SEC-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0104 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads [NFR-SEC-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PAY-01 PCI-DSS Log & Outbox Audit: Không xuất hiện PAN, CVV, `Password`, `Jwt:Key` hay `Billing:ServiceKey` trong container logs và RabbitMQ payloads' (Quét stdout/stderr của cả 10 container .NET/Gateway và payload trong các bảng `*OutboxMessages`) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Quét stdout/stderr của cả 10 container .NET/Gateway và payload trong các bảng `*OutboxMessages` |
| 8 | **Kết quả mong đợi** | 0 dòng log hay message sự kiện chứa thông tin thẻ hoặc bí mật hệ thống. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 105. NFR-SEC-0105 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query [NFR-SEC-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0105 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query [NFR-SEC-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query' (Kiểm tra DevTools Application tab trong và sau khi thanh toán trên `/register` & `/profile`) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Kiểm tra DevTools Application tab trong và sau khi thanh toán trên `/register` & `/profile` |
| 8 | **Kết quả mong đợi** | Dữ liệu thẻ chỉ tồn tại tạm thời trong React state bộ nhớ và bị hủy ngay khi rời trang. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 106. NFR-SEC-0106 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query [NFR-SEC-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0106 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query [NFR-SEC-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query' (Kiểm tra DevTools Application tab trong và sau khi thanh toán trên `/register` & `/profile`) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Kiểm tra DevTools Application tab trong và sau khi thanh toán trên `/register` & `/profile` |
| 8 | **Kết quả mong đợi** | Dữ liệu thẻ chỉ tồn tại tạm thời trong React state bộ nhớ và bị hủy ngay khi rời trang. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 107. NFR-SEC-0107 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query [NFR-SEC-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0107 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query [NFR-SEC-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PAY-01 PCI-DSS Browser Storage Audit: Không lưu PAN/CVV vào `localStorage`, `sessionStorage`, `IndexedDB` hay URL query' (Kiểm tra DevTools Application tab trong và sau khi thanh toán trên `/register` & `/profile`) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Kiểm tra DevTools Application tab trong và sau khi thanh toán trên `/register` & `/profile` |
| 8 | **Kết quả mong đợi** | Dữ liệu thẻ chỉ tồn tại tạm thời trong React state bộ nhớ và bị hủy ngay khi rời trang. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 108. NFR-SEC-0108 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên [NFR-SEC-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0108 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên [NFR-SEC-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên' (Guest gọi toàn bộ các API đọc công khai và kiểm tra từng trường JSON) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Guest gọi toàn bộ các API đọc công khai và kiểm tra từng trường JSON |
| 8 | **Kết quả mong đợi** | Chỉ trả tên hiển thị (`AuthorName`, `WinnerName`, `SenderName`); tuyệt đối không lộ `Email`, `Phone`, `PasswordHash`. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 109. NFR-SEC-0109 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên [NFR-SEC-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0109 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên [NFR-SEC-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên' (Guest gọi toàn bộ các API đọc công khai và kiểm tra từng trường JSON) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Guest gọi toàn bộ các API đọc công khai và kiểm tra từng trường JSON |
| 8 | **Kết quả mong đợi** | Chỉ trả tên hiển thị (`AuthorName`, `WinnerName`, `SenderName`); tuyệt đối không lộ `Email`, `Phone`, `PasswordHash`. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 110. NFR-SEC-0110 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên [NFR-SEC-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0110 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên [NFR-SEC-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-PRV-01 PII Privacy trên Public Endpoints: `GET /api/recipes`, `/api/contests/{id}/community-entries`, `/api/feedbacks/recipe/{id}`, `/api/announcements` không lộ Email/Phone/PasswordHash của thành viên' (Guest gọi toàn bộ các API đọc công khai và kiểm tra từng trường JSON) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Guest gọi toàn bộ các API đọc công khai và kiểm tra từng trường JSON |
| 8 | **Kết quả mong đợi** | Chỉ trả tên hiển thị (`AuthorName`, `WinnerName`, `SenderName`); tuyệt đối không lộ `Email`, `Phone`, `PasswordHash`. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 111. NFR-SEC-0111 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000` [NFR-SEC-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0111 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000` [NFR-SEC-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000`' (`Origin: https://evil-kitchen.test`) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; `Origin: https://evil-kitchen.test` |
| 8 | **Kết quả mong đợi** | Gateway KHÔNG trả header `Access-Control-Allow-Origin: https://evil-kitchen.test`; trình duyệt chặn đọc phản hồi cross-origin. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 112. NFR-SEC-0112 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000` [NFR-SEC-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0112 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000` [NFR-SEC-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000`' (`Origin: https://evil-kitchen.test`) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; `Origin: https://evil-kitchen.test` |
| 8 | **Kết quả mong đợi** | Gateway KHÔNG trả header `Access-Control-Allow-Origin: https://evil-kitchen.test`; trình duyệt chặn đọc phản hồi cross-origin. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 113. NFR-SEC-0113 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000` [NFR-SEC-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0113 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000` [NFR-SEC-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-TRN-01 CORS Strict Origin Allowlist: Origin lạ `https://evil-kitchen.test` gửi preflight `OPTIONS` và `GET` kèm credentials tới Gateway `:8000`' (`Origin: https://evil-kitchen.test`) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; `Origin: https://evil-kitchen.test` |
| 8 | **Kết quả mong đợi** | Gateway KHÔNG trả header `Access-Control-Allow-Origin: https://evil-kitchen.test`; trình duyệt chặn đọc phản hồi cross-origin. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 114. NFR-SEC-0114 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống [NFR-SEC-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0114 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống [NFR-SEC-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống' (Kiểm tra `gateway/Program.cs` L4–24) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Kiểm tra `gateway/Program.cs` L4–24 |
| 8 | **Kết quả mong đợi** | Khởi động thất bại ngay nếu `AllowedOrigins` rỗng; chỉ phản chiếu đúng các origin đã duyệt (`localhost:3000`, `5173`, ...). (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 115. NFR-SEC-0115 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống [NFR-SEC-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0115 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống [NFR-SEC-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống' (Kiểm tra `gateway/Program.cs` L4–24) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Kiểm tra `gateway/Program.cs` L4–24 |
| 8 | **Kết quả mong đợi** | Khởi động thất bại ngay nếu `AllowedOrigins` rỗng; chỉ phản chiếu đúng các origin đã duyệt (`localhost:3000`, `5173`, ...). (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 116. NFR-SEC-0116 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống [NFR-SEC-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0116 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống [NFR-SEC-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-TRN-01 CORS Wildcard Safety: Khi bật `AllowCredentials()`, Gateway bắt buộc dùng danh sách `AllowedOrigins` tường minh (không dùng `*`) và chặn khởi động nếu cấu hình trống' (Kiểm tra `gateway/Program.cs` L4–24) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Kiểm tra `gateway/Program.cs` L4–24 |
| 8 | **Kết quả mong đợi** | Khởi động thất bại ngay nếu `AllowedOrigins` rỗng; chỉ phản chiếu đúng các origin đã duyệt (`localhost:3000`, `5173`, ...). (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 117. NFR-SEC-0117 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly` [NFR-SEC-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0117 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly` [NFR-SEC-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly`' (Trang ngoại lai gửi cross-site POST tự động tới `/api/auth/refresh-token`) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Trang ngoại lai gửi cross-site POST tự động tới `/api/auth/refresh-token` |
| 8 | **Kết quả mong đợi** | Cờ `SameSite` trên cookie `refreshToken` + chính sách CORS + yêu cầu JSON/credentials ngăn chặn lạm dụng CSRF từ trang bên thứ 3. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 118. NFR-SEC-0118 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly` [NFR-SEC-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0118 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly` [NFR-SEC-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly`' (Trang ngoại lai gửi cross-site POST tự động tới `/api/auth/refresh-token`) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Trang ngoại lai gửi cross-site POST tự động tới `/api/auth/refresh-token` |
| 8 | **Kết quả mong đợi** | Cờ `SameSite` trên cookie `refreshToken` + chính sách CORS + yêu cầu JSON/credentials ngăn chặn lạm dụng CSRF từ trang bên thứ 3. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 119. NFR-SEC-0119 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly` [NFR-SEC-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0119 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly` [NFR-SEC-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly`. |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-CSRF-01 CSRF Protection trên `POST /api/auth/refresh-token` và `POST /api/auth/revoke-token` sử dụng Cookie `HttpOnly`' (Trang ngoại lai gửi cross-site POST tự động tới `/api/auth/refresh-token`) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Trang ngoại lai gửi cross-site POST tự động tới `/api/auth/refresh-token` |
| 8 | **Kết quả mong đợi** | Cờ `SameSite` trên cookie `refreshToken` + chính sách CORS + yêu cầu JSON/credentials ngăn chặn lạm dụng CSRF từ trang bên thứ 3. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 120. NFR-SEC-0120 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40) [NFR-SEC-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0120 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40) [NFR-SEC-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40)' (Kích hoạt một ngoại lệ chưa bắt ở môi trường `Production` trên `backend` và các microservice) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Kích hoạt một ngoại lệ chưa bắt ở môi trường `Production` trên `backend` và các microservice |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: `GlobalExceptionMiddleware` hiện trả `new List<string> { exception.Message }` cho client! Phải xác minh không lộ stack trace C#, chuỗi kết nối SQL hay cấu trúc bảng nội bộ, và ghi nhận khuyến nghị ẩn `exception.Message` thô khi `IsProduction()`. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 121. NFR-SEC-0121 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40) [NFR-SEC-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0121 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40) [NFR-SEC-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40)' (Kích hoạt một ngoại lệ chưa bắt ở môi trường `Production` trên `backend` và các microservice) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Kích hoạt một ngoại lệ chưa bắt ở môi trường `Production` trên `backend` và các microservice |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: `GlobalExceptionMiddleware` hiện trả `new List<string> { exception.Message }` cho client! Phải xác minh không lộ stack trace C#, chuỗi kết nối SQL hay cấu trúc bảng nội bộ, và ghi nhận khuyến nghị ẩn `exception.Message` thô khi `IsProduction()`. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 122. NFR-SEC-0122 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40) [NFR-SEC-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0122 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40) [NFR-SEC-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-ERR-01 Kiểm toán Rò rỉ Thông tin Lỗi Production (`GlobalExceptionMiddleware.cs` L39–40)' (Kích hoạt một ngoại lệ chưa bắt ở môi trường `Production` trên `backend` và các microservice) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Kích hoạt một ngoại lệ chưa bắt ở môi trường `Production` trên `backend` và các microservice |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: `GlobalExceptionMiddleware` hiện trả `new List<string> { exception.Message }` cho client! Phải xác minh không lộ stack trace C#, chuỗi kết nối SQL hay cấu trúc bảng nội bộ, và ghi nhận khuyến nghị ẩn `exception.Message` thô khi `IsProduction()`. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 123. NFR-SEC-0123 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`) [NFR-SEC-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0123 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`) [NFR-SEC-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`)' (Kiểm tra presence của `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`/`SAMEORIGIN`, `Referrer-Policy`, `Content-Security-Policy`, `Strict-Transport-Security`) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Kiểm tra presence của `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`/`SAMEORIGIN`, `Referrer-Policy`, `Content-Security-Policy`, `Strict-Transport-Security` |
| 8 | **Kết quả mong đợi** | Đối chiếu từng header với chuẩn `SEC-HDR-01` trong SRS-03; ghi nhận bất kỳ header nào còn thiếu trên Nginx/Kestrel để siết chặt cấu hình. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 124. NFR-SEC-0124 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`) [NFR-SEC-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0124 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`) [NFR-SEC-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`)' (Kiểm tra presence của `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`/`SAMEORIGIN`, `Referrer-Policy`, `Content-Security-Policy`, `Strict-Transport-Security`) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Kiểm tra presence của `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`/`SAMEORIGIN`, `Referrer-Policy`, `Content-Security-Policy`, `Strict-Transport-Security` |
| 8 | **Kết quả mong đợi** | Đối chiếu từng header với chuẩn `SEC-HDR-01` trong SRS-03; ghi nhận bất kỳ header nào còn thiếu trên Nginx/Kestrel để siết chặt cấu hình. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 125. NFR-SEC-0125 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`) [NFR-SEC-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0125 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`) [NFR-SEC-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-HDR-01 Kiểm toán HTTP Security Headers trên Nginx Frontend (`:3000`) và YARP Gateway (`:8000`)' (Kiểm tra presence của `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`/`SAMEORIGIN`, `Referrer-Policy`, `Content-Security-Policy`, `Strict-Transport-Security`) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Kiểm tra presence của `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`/`SAMEORIGIN`, `Referrer-Policy`, `Content-Security-Policy`, `Strict-Transport-Security` |
| 8 | **Kết quả mong đợi** | Đối chiếu từng header với chuẩn `SEC-HDR-01` trong SRS-03; ghi nhận bất kỳ header nào còn thiếu trên Nginx/Kestrel để siết chặt cấu hình. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 126. NFR-SEC-0126 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút) [NFR-SEC-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0126 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút) [NFR-SEC-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút)' (Gửi 6 lần `POST /api/auth/login` sai mật khẩu liên tiếp cho cùng 1 tài khoản) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Gửi 6 lần `POST /api/auth/login` sai mật khẩu liên tiếp cho cùng 1 tài khoản |
| 8 | **Kết quả mong đợi** | Kiểm chứng xem hệ thống đã kích hoạt khóa tạm thời 15 phút (`423/429`) theo `SEC-AUTH-03` hay chưa; nếu chưa có, ghi nhận khoảng trống nghiệm thu bảo mật. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 127. NFR-SEC-0127 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút) [NFR-SEC-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0127 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút) [NFR-SEC-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút)' (Gửi 6 lần `POST /api/auth/login` sai mật khẩu liên tiếp cho cùng 1 tài khoản) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Gửi 6 lần `POST /api/auth/login` sai mật khẩu liên tiếp cho cùng 1 tài khoản |
| 8 | **Kết quả mong đợi** | Kiểm chứng xem hệ thống đã kích hoạt khóa tạm thời 15 phút (`423/429`) theo `SEC-AUTH-03` hay chưa; nếu chưa có, ghi nhận khoảng trống nghiệm thu bảo mật. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 128. NFR-SEC-0128 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút) [NFR-SEC-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0128 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút) [NFR-SEC-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-AUTH-03 Kiểm toán Chống Brute-Force Đăng nhập (5 lần sai liên tiếp -> khóa tạm 15 phút)' (Gửi 6 lần `POST /api/auth/login` sai mật khẩu liên tiếp cho cùng 1 tài khoản) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Gửi 6 lần `POST /api/auth/login` sai mật khẩu liên tiếp cho cùng 1 tài khoản |
| 8 | **Kết quả mong đợi** | Kiểm chứng xem hệ thống đã kích hoạt khóa tạm thời 15 phút (`423/429`) theo `SEC-AUTH-03` hay chưa; nếu chưa có, ghi nhận khoảng trống nghiệm thu bảo mật. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 129. NFR-SEC-0129 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự) [NFR-SEC-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0129 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự) [NFR-SEC-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự)' (Đăng ký mật khẩu `'123456'` (6 chữ số không chữ hoa/thường) trên `/register` và `/api/auth/register`) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Đăng ký mật khẩu `'123456'` (6 chữ số không chữ hoa/thường) trên `/register` và `/api/auth/register` |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: `RegisterPage.jsx` L49 chỉ kiểm tra `length < 6`; đối chiếu với `AuthDtos` backend và ghi nhận độ lệch so với `SEC-AUTH-04` trong SRS-03. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 130. NFR-SEC-0130 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự) [NFR-SEC-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0130 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự) [NFR-SEC-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự)' (Đăng ký mật khẩu `'123456'` (6 chữ số không chữ hoa/thường) trên `/register` và `/api/auth/register`) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Đăng ký mật khẩu `'123456'` (6 chữ số không chữ hoa/thường) trên `/register` và `/api/auth/register` |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: `RegisterPage.jsx` L49 chỉ kiểm tra `length < 6`; đối chiếu với `AuthDtos` backend và ghi nhận độ lệch so với `SEC-AUTH-04` trong SRS-03. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 131. NFR-SEC-0131 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự) [NFR-SEC-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0131 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự) [NFR-SEC-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-AUTH-04 Kiểm toán Độ mạnh Mật khẩu: Đối chiếu SRS (`>= 8` ký tự, Hoa + Thường + Số) vs Code hiện tại (`>= 6` ký tự)' (Đăng ký mật khẩu `'123456'` (6 chữ số không chữ hoa/thường) trên `/register` và `/api/auth/register`) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Đăng ký mật khẩu `'123456'` (6 chữ số không chữ hoa/thường) trên `/register` và `/api/auth/register` |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: `RegisterPage.jsx` L49 chỉ kiểm tra `length < 6`; đối chiếu với `AuthDtos` backend và ghi nhận độ lệch so với `SEC-AUTH-04` trong SRS-03. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 132. NFR-SEC-0132 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP) [NFR-SEC-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0132 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP) [NFR-SEC-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP)' (Bắn burst 15 request/phút từ cùng IP test vào `/api/auth/login`, `/api/feedbacks`, `/api/contests/{id}/entries`) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Bắn burst 15 request/phút từ cùng IP test vào `/api/auth/login`, `/api/feedbacks`, `/api/contests/{id}/entries` |
| 8 | **Kết quả mong đợi** | Kiểm chứng phản hồi `429 Too Many Requests` hoặc ghi nhận yêu cầu bật ASP.NET Core `RateLimiter` tại YARP Gateway. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 133. NFR-SEC-0133 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP) [NFR-SEC-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0133 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP) [NFR-SEC-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP)' (Bắn burst 15 request/phút từ cùng IP test vào `/api/auth/login`, `/api/feedbacks`, `/api/contests/{id}/entries`) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Bắn burst 15 request/phút từ cùng IP test vào `/api/auth/login`, `/api/feedbacks`, `/api/contests/{id}/entries` |
| 8 | **Kết quả mong đợi** | Kiểm chứng phản hồi `429 Too Many Requests` hoặc ghi nhận yêu cầu bật ASP.NET Core `RateLimiter` tại YARP Gateway. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 134. NFR-SEC-0134 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP) [NFR-SEC-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0134 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP) [NFR-SEC-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-ABU-01 Kiểm toán Rate Limiting chống Spam (`login` 10 req/phút/IP; `feedback` & `contest entry` 5 req/phút/IP)' (Bắn burst 15 request/phút từ cùng IP test vào `/api/auth/login`, `/api/feedbacks`, `/api/contests/{id}/entries`) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Bắn burst 15 request/phút từ cùng IP test vào `/api/auth/login`, `/api/feedbacks`, `/api/contests/{id}/entries` |
| 8 | **Kết quả mong đợi** | Kiểm chứng phản hồi `429 Too Many Requests` hoặc ghi nhận yêu cầu bật ASP.NET Core `RateLimiter` tại YARP Gateway. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 135. NFR-SEC-0135 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role) [NFR-SEC-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0135 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role) [NFR-SEC-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role)' (Thực hiện lần lượt 6 thao tác nhạy cảm và trích xuất structured logs) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Thực hiện lần lượt 6 thao tác nhạy cảm và trích xuất structured logs |
| 8 | **Kết quả mong đợi** | Mỗi hành động đều có bản ghi log chứa thời gian UTC, Actor/UserId, hành động và ID tài nguyên mà không chứa bí mật. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 136. NFR-SEC-0136 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role) [NFR-SEC-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0136 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role) [NFR-SEC-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role)' (Thực hiện lần lượt 6 thao tác nhạy cảm và trích xuất structured logs) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Thực hiện lần lượt 6 thao tác nhạy cảm và trích xuất structured logs |
| 8 | **Kết quả mong đợi** | Mỗi hành động đều có bản ghi log chứa thời gian UTC, Actor/UserId, hành động và ID tài nguyên mà không chứa bí mật. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 137. NFR-SEC-0137 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role) [NFR-SEC-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0137 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role) [NFR-SEC-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-LOG-01 Kiểm toán Nhật ký Audit cho các hành động nhạy cảm (Login, Đổi mật khẩu, Tạo/Xóa Contest, Công bố Winner, Xóa nội dung, Đổi Role)' (Thực hiện lần lượt 6 thao tác nhạy cảm và trích xuất structured logs) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Thực hiện lần lượt 6 thao tác nhạy cảm và trích xuất structured logs |
| 8 | **Kết quả mong đợi** | Mỗi hành động đều có bản ghi log chứa thời gian UTC, Actor/UserId, hành động và ID tài nguyên mà không chứa bí mật. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 138. NFR-SEC-0138 — Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`) [NFR-SEC-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0138 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm chứng trực tiếp trên Stack Production Compose] — SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`) [NFR-SEC-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm chứng trực tiếp trên Stack Production Compose): SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`)' (Quét toàn bộ kho mã nguồn tìm hardcoded connection strings, JWT keys, Cloudinary/Firebase secrets) trong chế độ 'Kiểm chứng trực tiếp trên Stack Production Compose'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm chứng trực tiếp trên Stack Production Compose'; Quét toàn bộ kho mã nguồn tìm hardcoded connection strings, JWT keys, Cloudinary/Firebase secrets |
| 8 | **Kết quả mong đợi** | `docker-compose.yml` dùng `${VAR:?VAR_required}` bắt buộc truyền từ biến môi trường ngoài; không commit khóa thật vào Git. (Xác nhận hành vi runtime thực tế trên cụm container chạy ASPNETCORE_ENVIRONMENT=Production qua cổng :3000/:8000.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 139. NFR-SEC-0139 — Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`) [NFR-SEC-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0139 |
| 3 | **Tên kiểm thử** | Security Governance [Kiểm tra hồi quy tự động (Automated Regression Gate)] — SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`) [NFR-SEC-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Kiểm tra hồi quy tự động (Automated Regression Gate)): SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`)' (Quét toàn bộ kho mã nguồn tìm hardcoded connection strings, JWT keys, Cloudinary/Firebase secrets) trong chế độ 'Kiểm tra hồi quy tự động (Automated Regression Gate)'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Kiểm tra hồi quy tự động (Automated Regression Gate)'; Quét toàn bộ kho mã nguồn tìm hardcoded connection strings, JWT keys, Cloudinary/Firebase secrets |
| 8 | **Kết quả mong đợi** | `docker-compose.yml` dùng `${VAR:?VAR_required}` bắt buộc truyền từ biến môi trường ngoài; không commit khóa thật vào Git. (Đóng gói tiêu chí thành assertion tự động trong pipeline CI để chặn hồi quy ngay khi cấu hình hoặc code bị nới lỏng.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |

### 140. NFR-SEC-0140 — Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`) [NFR-SEC-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | NFR-SEC-0140 |
| 3 | **Tên kiểm thử** | Security Governance [Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE] — SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`) [NFR-SEC-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm toán tuân thủ bảo mật hệ thống (Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE): SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`). |
| 5 | **Môi trường kiểm thử** | Môi trường Security QA cô lập (Docker Compose `jamesthew-internal-net` ở `ASPNETCORE_ENVIRONMENT=Production`); Playwright + HTTP client kiểm thử có kiểm soát qua YARP Gateway (:8000); chỉ dùng chuỗi sentinel tổng hợp an toàn (tuyệt đối không quét phá hoại hay dùng thẻ/bí mật thật); thu thập HTTP response, SQL state và container logs đã scrub. |
| 6 | **Các bước thực hiện** | 1. Thực thi kịch bản 'SEC-CFG-01 Kiểm toán Bí mật Mã nguồn & Biến môi trường (`.env.example`, `appsettings.json`, `docker-compose.yml`)' (Quét toàn bộ kho mã nguồn tìm hardcoded connection strings, JWT keys, Cloudinary/Firebase secrets) trong chế độ 'Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'.<br>2. Thu thập bằng chứng HTTP headers/body, DB snapshot và structured logs.<br>3. Đối chiếu tiêu chí Pass/Fail/Defect theo SRS-03. |
| 7 | **Dữ liệu để kiểm thử** | mode='Đối chiếu Hồ sơ Nghiệm thu SRS-03 & STRIDE'; Quét toàn bộ kho mã nguồn tìm hardcoded connection strings, JWT keys, Cloudinary/Firebase secrets |
| 8 | **Kết quả mong đợi** | `docker-compose.yml` dùng `${VAR:?VAR_required}` bắt buộc truyền từ biến môi trường ngoài; không commit khóa thật vào Git. (Lưu vết bằng chứng đối chiếu 1-1 với mã yêu cầu trong 03-srs-security.md và phân loại rõ Pass / Architectural Finding.) |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/03-srs-security.md; GatewayTokenPropagationMiddleware; SafeUrl/SafeInternalPath; OWASP Top 10. |
