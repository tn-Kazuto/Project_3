# Đặc tả Use Case — James Thew Culinary Portal

## Kiểm soát tài liệu

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | `JT-UC-2.1` |
| Sản phẩm | James Thew Culinary Portal |
| Phiên bản & Ngày chốt | **2.1 · 25-12-2026** (Đối chiếu trực tiếp toàn bộ Controller & Route hiện hành) |
| Vai trò rà soát | Senior Business Analyst |
| Quy mô đặc tả | **7 Actor** (4 người dùng + 3 hệ thống ngoài) · **14 Use Case** · **4 nhóm sơ đồ UML** |
| Căn cứ xác minh | `backend/Controllers/*`, `services/*/Controllers/*`, `AppConstants.RoleGroups`, `frontend/src/App.jsx` |
| Bản xuất Word | [`report/UseCases.docx`](../../report/UseCases.docx) (`9` trang, 4 sơ đồ UML PNG mới) |

---

## 1. Danh mục Actor & Phân quyền Thực tế

| Actor | Loại | Vai trò & phạm vi quyền đã xác minh trong mã nguồn |
|---|---|---|
| Guest | Người dùng | Người chưa đăng nhập. Xem nội dung Free/preview, 7 FAQ, cuộc thi, công bố; nộp bài thi, vote, gửi feedback/bình luận và chia sẻ công thức. |
| Member | Người dùng | Role `MEMBER`. Quyền xem bài Member-only phụ thuộc hạn subscription. Được tạo/sửa/xóa Recipe & Tip cá nhân, gia hạn gói, upload media, dự thi, vote và nhận thông báo. |
| Chef | Người dùng | Role `CHEF`. Được miễn kiểm tra subscription khi xem nội dung trả phí. Quản lý Recipe cá nhân, upload media, xem doanh thu 90% tại `/chef` (**không tạo/sửa/xóa Tip**). |
| Admin | Người dùng | Role `ADMIN`. Toàn quyền quản trị Catalog (gồm gắn cờ `IsFree`), Contest, Announcement, User/Chef, Doanh thu 10%/90%, Broadcast/Lịch thông báo và Feedback. |
| Billing / Payment Service | Hệ thống ngoài | Cổng thanh toán mô phỏng & dịch vụ quản lý subscription (gọi HTTP đồng bộ bởi Billing; chỉ lưu `CardLast4` & `CardHolderName`). |
| Media Provider | Hệ thống ngoài | Cloudinary CDN nhận tệp trực tiếp theo Signed Upload Ticket và trả `SecureUrl` sau xác thực chữ ký. |
| Notification Provider | Hệ thống ngoài | SignalR realtime hub, Firebase Cloud Messaging (Web/Android Push) và SMTP Email dispatcher. |

### Điểm phân quyền quan trọng đã xác minh từ `AppConstants.RoleGroups`

- `ContentCreators = ADMIN, CHEF, MEMBER` → Quyền tạo/sửa/xóa **Recipe** và upload **Media** qua `/api/media`.
- `TipCreators = ADMIN, MEMBER` → **`CHEF` KHÔNG có quyền tạo/sửa/xóa Tip** (API trả `HTTP 403`; Chef tập trung chuyên môn Recipe).
- `EditorialChefs = ADMIN, CHEF` → Truy cập thống kê doanh thu chia 90% (`/api/users/chef/revenue`) và phát VIP alert khi đăng Recipe mới.
- `FullRepertoireAccess / AuthenticatedUsers = ADMIN, CHEF, MEMBER` → Xem hồ sơ, thông báo và lịch sử thanh toán cá nhân.

---

## 2. Sơ đồ Use Case & Bảng Quan hệ UML

```mermaid
flowchart LR
    Guest([Guest])
    Member([Member])
    Chef([Chef])
    Admin([Admin])
    Payment[Payment Service]
    Media[Media Provider]
    Notify[Notification Provider]

    subgraph Portal[James Thew Culinary Portal]
        AUTH01([UC-AUTH-01: Register & Checkout])
        AUTH02([UC-AUTH-02: Login / Refresh / Logout])
        PRO01([UC-PRO-01: Profile, Password & History])
        CAT01([UC-CAT-01: Browse Recipes, Tips & 7 FAQs])
        CAT02([UC-CAT-02: Manage Content & Chef Studio])
        SUB01([UC-SUB-01: Buy / Renew Subscription])
        CON01([UC-CON-01: Manage Contests & Entries])
        CON02([UC-CON-02: View Contests & Submit Entry])
        CON03([UC-CON-03: Community Entries & Vote])
        CON04([UC-CON-04: Select Winner & Announce])
        COM01([UC-COM-01: Feedback, Comments & Share])
        EXT01([UC-EXT-01: Signed Media Upload])
        EXT02([UC-EXT-02: Notifications, Push & Schedules])
        ADM01([UC-ADM-01: Users/Chefs, Revenue & Feedback])
    end

    Guest --> AUTH01
    Guest --> AUTH02
    Guest --> CAT01
    Guest --> CON02
    Guest --> CON03
    Guest --> COM01

    Member --> AUTH02
    Member --> PRO01
    Member --> CAT01
    Member --> CAT02
    Member --> SUB01
    Member --> CON02
    Member --> CON03
    Member --> COM01
    Member --> EXT01
    Member --> EXT02

    Chef --> AUTH02
    Chef --> PRO01
    Chef --> CAT01
    Chef --> CAT02
    Chef --> EXT01
    Chef --> EXT02

    Admin --> AUTH02
    Admin --> PRO01
    Admin --> CAT01
    Admin --> CAT02
    Admin --> CON01
    Admin --> CON04
    Admin --> EXT01
    Admin --> EXT02
    Admin --> ADM01

    AUTH01 -. "<<call>>" .-> Payment
    SUB01 -. "<<call>>" .-> Payment
    EXT01 -. "<<call>>" .-> Media
    CON04 -. "<<call>>" .-> Notify
    EXT02 -. "<<call>>" .-> Notify

    PRO01 -. "<<include>>" .-> AUTH02
    CAT02 -. "<<include>>" .-> AUTH02
    SUB01 -. "<<include>>" .-> AUTH02
    EXT01 -. "<<include>>" .-> AUTH02
    EXT02 -. "<<include>>" .-> AUTH02
    CON01 -. "<<include>>" .-> AUTH02
    CON04 -. "<<include>>" .-> AUTH02
    ADM01 -. "<<include>>" .-> AUTH02
```

### Bảng quan hệ UML giữa các thành phần (`«include»` / `«call»`)

| Use Case nguồn | Quan hệ | Đích | Căn cứ nghiệp vụ trong đặc tả & mã nguồn |
|---|---|---|---|
| `UC-PRO-01` | `«include»` | `UC-AUTH-02` | Yêu cầu JWT hợp lệ để xem/sửa hồ sơ, đổi mật khẩu và xem lịch sử giao dịch. |
| `UC-CAT-02` | `«include»` | `UC-AUTH-02` | Yêu cầu đăng nhập đúng `RoleGroups` (`ContentCreators` / `TipCreators` / `EditorialChefs`). |
| `UC-SUB-01` | `«include»` | `UC-AUTH-02` | Mua/gia hạn subscription gắn với `UserId` trong JWT. |
| `UC-EXT-01` | `«include»` | `UC-AUTH-02` | Cấp Signed Upload Ticket bắt buộc Role `ADMIN`/`CHEF`/`MEMBER`. |
| `UC-EXT-02` | `«include»` | `UC-AUTH-02` | Đọc thông báo & đăng ký FCM device token theo `UserId` (trừ `/push-config`). |
| `UC-CON-01` | `«include»` | `UC-AUTH-02` | Yêu cầu Role `ADMIN` để tạo/xóa cuộc thi và xem toàn bộ bài nộp. |
| `UC-CON-04` | `«include»` | `UC-AUTH-02` | Chỉ Role `ADMIN` được chọn người thắng và tạo/xóa Announcement. |
| `UC-ADM-01` | `«include»` | `UC-AUTH-02` | Chỉ Role `ADMIN` được quản lý User/Chef, doanh thu 10%/90% và xóa Feedback. |
| `UC-AUTH-01` | `«call»` | Payment Service | Thanh toán checkout mô phỏng khi đăng ký tài khoản mới. |
| `UC-SUB-01` | `«call»` | Payment Service | Billing gọi HTTP đồng bộ sang PaymentService để trừ phí và lưu `CardLast4`. |
| `UC-EXT-01` | `«call»` | Media Provider | Upload tệp trực tiếp lên Cloudinary bằng chữ ký `SHA1`/`SHA256`. |
| `UC-CON-04` | `«call»` | Notification Provider | Phát sự kiện `contest.announced` để gửi thông báo/email cho người thắng. |
| `UC-EXT-02` | `«call»` | Notification Provider | Phát realtime SignalR, FCM Push và email SMTP (nếu được cấu hình). |

---

## 3. Danh mục Tổng hợp 14 Use Case & Ánh xạ Route / API

| Mã UC | Tên Use Case | Actor chính | Route UI / API chính | Liên kết SRS |
|---|---|---|---|---|
| `UC-AUTH-01` | Đăng ký thành viên & checkout | Guest | `/register` · `POST /api/auth/register` | FR-AUTH-01, FR-SUB-01 |
| `UC-AUTH-02` | Đăng nhập & duy trì phiên | All users | `/login` · `/api/auth/{login,refresh-token,logout,me}` | FR-AUTH-02–04 |
| `UC-PRO-01` | Hồ sơ, đổi mật khẩu & lịch sử | Member, Chef, Admin | `/profile` · `/api/users/{profile,change-password}` | FR-AUTH-05–06 |
| `UC-CAT-01` | Tìm & xem Recipe/Tip/FAQ | All users | `/recipes`, `/tips`, `/faqs` · `GET /api/{recipes,tips,faqs}` | FR-CAT-01–02, 07 |
| `UC-CAT-02` | Nội dung cá nhân & Chef Studio | Member, Chef\*, Admin | `/my-recipes`, `/chef` · `/api/{recipes,tips,users/chef/revenue}` | FR-CAT-03–06 |
| `UC-SUB-01` | Mua / gia hạn Subscription | Member | `/profile` · `POST /api/subscriptions/checkout` | FR-SUB-01–05 |
| `UC-CON-01` | Quản lý cuộc thi (Admin) | Admin | `/admin?tab=contests` · `POST/DELETE /api/contests` | FR-CON-01–02, 04 |
| `UC-CON-02` | Xem cuộc thi & nộp bài thi | Guest, Member | `/contests/:id` · `POST /api/contests/{id}/entries` | FR-CON-03 |
| `UC-CON-03` | Xem bài cộng đồng & bình chọn | Guest, Member | `/contests/:id` · `POST .../entries/{entryId}/vote` | FR-CON-05, 07 |
| `UC-CON-04` | Chọn người thắng & công bố | Admin | `/announcements` · `PUT .../winner`, `/api/announcements` | FR-CON-06, FR-COM-01 |
| `UC-COM-01` | Feedback, bình luận & share | Guest, Member | `/feedback`, `/recipes/:id` · `/api/{feedbacks,recipes/*/share}` | FR-COM-02, 04–05 |
| `UC-EXT-01` | Upload Media (Signed Ticket) | Member, Chef, Admin | `POST /api/media/upload-ticket[/{id}/complete]` | FR-EXT-01 |
| `UC-EXT-02` | Thông báo, Push & Lịch định kỳ | Member, Chef, Admin | `/admin?tab=notifications` · `/api/notifications/*` | FR-EXT-02–03 |
| `UC-ADM-01` | Quản trị User/Chef/Doanh thu/FB | Admin | `/admin?tab=members,feedback` · `/api/users/admin/*` | FR-AUTH-07, FR-COM-03 |

*\*Chef chỉ quản lý Recipe (không tạo/sửa/xóa Tip theo `TipCreators`) và xem doanh thu chia 90% tại Chef Studio (`/chef`).*

---

## 4. Đặc tả Chi tiết 14 Use Case (Chuẩn Senior BA)

### UC-AUTH-01 — Đăng ký thành viên và checkout ban đầu

- **Mục tiêu:** Tạo tài khoản `MEMBER` mới và kích hoạt gói thành viên khi thanh toán mô phỏng thành công.
- **Actor chính / phụ:** Chính: Guest · Phụ: Billing / Payment Service.
- **Route UI & API:** UI: `/register` | API: `POST /api/auth/register` (`AllowAnonymous`).
- **Điều kiện trước:** Guest chưa sử dụng email/username đã đăng ký; chọn gói `MONTHLY` hoặc `YEARLY`.
- **Luồng chính:**
  1. Guest nhập thông tin tài khoản (`Username`, `Email`, `FullName`, `Phone` tùy chọn, `Password`).
  2. Guest chọn gói Monthly (`$10`/30 ngày) hoặc Yearly (`$100`/365 ngày) và nhập thẻ mô phỏng.
  3. Server validate dữ liệu, kiểm tra duy nhất `Email`/`Username` và tự tính giá gói (bỏ qua giá client).
  4. Server gọi quy trình thanh toán Billing/Payment; tạo Subscription và bản ghi Payment (chỉ lưu `CardLast4`).
  5. Server cấp JWT access token, đặt HttpOnly refresh cookie và trả hồ sơ User mới.
- **Luồng thay thế / Ngoại lệ:**
  - A1: Email/username trùng → từ chối tạo tài khoản, báo rõ trường trùng.
  - A2: Thiếu/sai trường hoặc gói không hợp lệ → `HTTP 400` validation error.
  - A3: Lỗi thanh toán 4xx (vd thẻ bị từ chối `4000000000000002`) → xóa tài khoản vừa tạo (rollback), không kích hoạt quyền.
  - A4: Lỗi 5xx/timeout từ Billing → giữ tài khoản ở trạng thái pending (chưa cấp quyền premium) và hướng dẫn đăng nhập checkout lại.
- **Điều kiện sau:** Tài khoản và quyền thành viên phản ánh đúng kết quả thanh toán; tuyệt đối không lưu PAN/CVV.
- **Quy tắc đã xác minh:** `AuthService.cs` hỗ trợ 2 chế độ: `RegisterWithBillingAsync` (saga + rollback khi lỗi 4xx) và `RegisterLegacyAsync` (transaction nguyên tử `User + Payment + RefreshToken`).

### UC-AUTH-02 — Đăng nhập, làm mới & thu hồi phiên

- **Mục tiêu:** Xác thực người dùng bằng JWT ngắn hạn và duy trì phiên an toàn qua HttpOnly Refresh Cookie.
- **Actor chính / phụ:** Chính: Guest, Member, Chef, Admin · Phụ: Không.
- **Route UI & API:** UI: `/login` | API: `POST /api/auth/login`, `/refresh-token`, `/revoke-token`, `/logout`; `GET /api/auth/me`.
- **Điều kiện trước:** Tài khoản tồn tại trong `JamesThewDb`.
- **Luồng chính:**
  1. Người dùng nhập Email/Username và mật khẩu tại trang `/login`.
  2. Server xác thực BCrypt `PasswordHash`; tạo JWT access token và `RefreshToken` (lưu `CreatedByIp`).
  3. Client giữ access token và nhận `RefreshToken` qua cookie HttpOnly.
  4. Khi access token hết hạn, client gọi `POST /api/auth/refresh-token`; server thu hồi token cũ (`RevokedByIp`, `ReplacedByToken`) và cấp cặp token mới.
  5. Khi đăng xuất, server thu hồi refresh token và xóa cookie.
- **Luồng thay thế / Ngoại lệ:**
  - Thông tin đăng nhập sai → `HTTP 401 Unauthorized`.
  - Refresh token thiếu/hết hạn/đã thu hồi → từ chối cấp lại và xóa cookie.
- **Điều kiện sau:** Chỉ phiên có `RefreshToken` đang hiệu lực mới gia hạn được JWT; lịch sử rotation được lưu vết đầy đủ.
- **Quy tắc đã xác minh:** Bảng `RefreshTokens` (`JamesThewDb`) đánh Unique Index trên `Token`; các trạng thái `IsExpired`/`IsRevoked`/`IsActive` tính toán runtime (`[NotMapped]`).

### UC-PRO-01 — Xem/cập nhật hồ sơ, đổi mật khẩu & lịch sử giao dịch

- **Mục tiêu:** Cho phép người dùng đã đăng nhập quản lý thông tin cá nhân, mật khẩu và xem gói/lịch sử thanh toán.
- **Actor chính / phụ:** Chính: Member, Chef, Admin · Phụ: Billing Service.
- **Route UI & API:** UI: `/profile` | API: `GET/PUT /api/users/profile`, `POST /api/users/change-password`, `GET /api/subscriptions/me`, `GET /api/payments/me`.
- **Điều kiện trước:** Đã đăng nhập (JWT hợp lệ). Include: `UC-AUTH-02`.
- **Luồng chính:**
  1. Actor mở `/profile`; server lấy `UserId` trực tiếp từ JWT claim `NameIdentifier`.
  2. Hệ thống hiển thị hồ sơ, trạng thái gói hiện tại (`GET /api/subscriptions/me`) và lịch sử giao dịch (`GET /api/payments/me`).
  3. Actor chỉnh sửa thông tin cho phép (`FullName`, `Phone`) và lưu qua `PUT /api/users/profile`.
  4. Khi đổi mật khẩu, actor nhập mật khẩu hiện tại và mật khẩu mới qua `POST /api/users/change-password`.
- **Luồng thay thế / Ngoại lệ:**
  - Token thiếu/hết hạn → `HTTP 401`.
  - Mật khẩu hiện tại sai hoặc dữ liệu không hợp lệ → `HTTP 400` kèm thông báo lỗi.
  - Không cho phép client tự sửa `UserId` hoặc `Role` của bản thân/người khác.
- **Điều kiện sau:** Chỉ hồ sơ và mật khẩu của đúng chủ sở hữu token được cập nhật.

### UC-CAT-01 — Tìm kiếm & xem Công thức, Mẹo, Danh mục & FAQ

- **Mục tiêu:** Cung cấp khả năng tra cứu, lọc phân trang và kiểm soát hiển thị nội dung Free vs Member-only.
- **Actor chính / phụ:** Chính: Guest, Member, Chef, Admin · Phụ: Catalog / Billing (fallback quyền).
- **Route UI & API:** UI: `/`, `/recipes`, `/recipes/:id`, `/tips`, `/faqs` | API: `GET /api/recipes`, `/paged`, `/{id}`; `/api/tips`, `/paged`, `/{id}`; `/api/categories`; `/api/faqs`.
- **Điều kiện trước:** Không yêu cầu đăng nhập đối với nội dung công khai.
- **Luồng chính:**
  1. Actor mở `/recipes`, `/tips` hoặc `/faqs`; lọc theo từ khóa, category hoặc trang.
  2. Actor mở chi tiết một công thức (`/recipes/:id`) hoặc mẹo.
  3. Server kiểm tra quyền truy cập thông qua `CatalogEntitlementService`.
  4. Nếu là bài Free hoặc actor đủ quyền → trả toàn văn (nguyên liệu, cách nấu, video/talkshow/liveshow).
  5. Tại `/faqs`, hệ thống trả đúng `7` câu FAQ seed sắp xếp tăng dần theo `DisplayOrder`.
- **Luồng thay thế / Ngoại lệ:**
  - A1: Không có kết quả → hiển thị trạng thái rỗng kèm tùy chọn xóa bộ lọc.
  - A2: Guest hoặc Member hết hạn xem bài Member-only → server lược bỏ nội dung độc quyền (chỉ trả preview an toàn) và hiển thị lời mời đăng nhập/gia hạn.
  - A3: API lỗi → hiển thị thông báo thân thiện và nút thử lại.
- **Điều kiện sau:** Nội dung Member-only không bị rò rỉ trong payload API cho actor chưa đủ quyền.
- **Quy tắc đã xác minh:** Thứ tự kiểm tra quyền (`CatalogEntitlementService.cs`): `ADMIN`/`CHEF` bypass → Redis cache (`TTL <= 60s`) → `UserEntitlementProjections` → HTTP fallback Billing.

### UC-CAT-02 — Quản lý nội dung cá nhân & Chef Studio

- **Mục tiêu:** Cho phép đóng góp/sửa/xóa bài viết theo đúng quyền Role và xem doanh thu chia sẻ 90% tại Chef Studio.
- **Actor chính / phụ:** Chính: Member, Chef, Admin · Phụ: Không.
- **Route UI & API:** UI: `/my-recipes`, `/chef` | API: `/api/recipes` (`my-recipes`, `POST`, `PUT`, `DELETE`); `/api/tips` (`my-tips`, `POST`, `PUT`, `DELETE`); `GET /api/users/chef/revenue`.
- **Điều kiện trước:** Đã đăng nhập với Role phù hợp. Include: `UC-AUTH-02`.
- **Luồng chính:**
  1. Actor mở `/my-recipes` (Member/Chef/Admin) hoặc `/chef` (Chef/Admin).
  2. Để quản lý Recipe: tạo/sửa/xóa bài do mình sở hữu (hoặc mọi bài nếu là Admin).
  3. Để quản lý Tip: Member/Admin tạo/sửa/xóa mẹo vặt của mình.
  4. Chef/Admin tại `/chef` xem số subscriber, doanh thu gộp và sổ cái chia 90% (`GET /api/users/chef/revenue`).
- **Luồng thay thế / Ngoại lệ:**
  - `CHEF` gọi API tạo/sửa/xóa Tip → `HTTP 403 Forbidden` (`TipCreators = ADMIN,MEMBER`).
  - Sửa/xóa bài của người khác (không phải Admin) → `HTTP 403`/`404`.
  - Member/Chef không được tự bật cờ `IsFree` (chỉ Admin mới quản lý quyền hiển thị Free/Member-only).
- **Điều kiện sau:** Bài mới gắn đúng `AuthorId`; bài xuất bản bởi `ADMIN`/`CHEF` phát sự kiện `recipe.published` tới VIP subscribers.
- **Quy tắc đã xác minh:** `AppConstants.RoleGroups` quy định rõ: `ContentCreators = ADMIN,CHEF,MEMBER`; `TipCreators = ADMIN,MEMBER`; `EditorialChefs = ADMIN,CHEF`.

### UC-SUB-01 — Mua hoặc gia hạn Subscription

- **Mục tiêu:** Kích hoạt mới hoặc gia hạn quyền truy cập nội dung Member-only với bảo vệ chống trừ tiền trùng.
- **Actor chính / phụ:** Chính: Member · Phụ: Billing Service & Payment Service.
- **Route UI & API:** UI: `/profile` | API: `POST /api/subscriptions/checkout` (bắt buộc header `Idempotency-Key`), `POST /api/users/subscription/renew`.
- **Điều kiện trước:** Đã đăng nhập. Include: `UC-AUTH-02`.
- **Luồng chính:**
  1. Member mở `/profile`, chọn gói `MONTHLY` (`$10`/30 ngày) hoặc `YEARLY` (`$100`/365 ngày).
  2. Client sinh `Idempotency-Key` và gửi thông tin thẻ mô phỏng.
  3. Billing gọi HTTP đồng bộ sang PaymentService (`PaymentGatewayClient.ChargeAsync`) để tạo `PaymentRecord` (`CardLast4`).
  4. Trong transaction Serializable, Billing kiểm tra trùng `IdempotencyKey`, tạo `SubscriptionRecord`, tính 10% Admin / 90% Chef và ghi outbox `subscription.activated`.
  5. Hệ thống trả trạng thái gói mới; Catalog/Notification cập nhật projection bất đồng bộ.
- **Luồng thay thế / Ngoại lệ:**
  - Thiếu `Idempotency-Key` → `HTTP 400`.
  - Gửi lặp cùng `(UserId, IdempotencyKey)` → trả lại kết quả giao dịch cũ, không tạo giao dịch trùng.
  - Thẻ bị từ chối/sai định dạng `MM/YY`/CVV → `HTTP 400`, không gia hạn.
- **Điều kiện sau:** Hạn subscription nối tiếp từ `EndDateUtc` cũ nếu gói vẫn còn hạn, hoặc tính từ thời điểm hiện tại nếu đã hết hạn.
- **Quy tắc đã xác minh:** `BillingApplicationService.cs` tách 10%/90% bằng `AppConstants.RevenueSplit.CalculateSplit(amount)` và gọi PaymentService đồng bộ qua HTTP (không qua RabbitMQ).

### UC-CON-01 — Quản lý cuộc thi & xem bài nộp (Admin)

- **Mục tiêu:** Cho phép Admin tạo, xóa cuộc thi và xem toàn bộ bài dự thi đã nộp (kể cả thông tin liên hệ Guest).
- **Actor chính / phụ:** Chính: Admin · Phụ: Không.
- **Route UI & API:** UI: `/admin?tab=contests` | API: `POST /api/contests`, `DELETE /api/contests/{id}`, `GET /api/contests/{id}/entries`.
- **Điều kiện trước:** Admin đã đăng nhập. Include: `UC-AUTH-02`.
- **Luồng chính:**
  1. Admin mở tab Contests trong Admin Dashboard.
  2. Tạo cuộc thi với `Title`, `Description`, `ContestType` (`RECIPE | TIP`), `StartDate`, `EndDate`, `IsActive`.
  3. Xem danh sách toàn bộ bài dự thi có phân trang của từng cuộc thi.
  4. Xóa cuộc thi khi cần thiết theo chính sách quản trị.
- **Luồng thay thế / Ngoại lệ:**
  - `EndDate <= StartDate` hoặc `ContestType` khác `RECIPE`/`TIP` → `HTTP 400`.
  - Actor không phải Admin → `HTTP 401`/`403`.
- **Điều kiện sau:** Cuộc thi mới phát outbox `contest.created`; dữ liệu xóa cascade các bài dự thi và vote liên quan.

### UC-CON-02 — Xem cuộc thi & nộp bài dự thi

- **Mục tiêu:** Cho phép Guest hoặc Member xem danh sách/chi tiết cuộc thi và nộp bài dự thi đúng thể lệ.
- **Actor chính / phụ:** Chính: Guest, Member · Phụ: Không.
- **Route UI & API:** UI: `/contests`, `/contests/:id` | API: `GET /api/contests`, `/summary`, `/paged`, `/{id}`; `POST /api/contests/{id}/entries`.
- **Điều kiện trước:** Cuộc thi tồn tại, `IsActive = true` và đang nằm trong khoảng `StartDate..EndDate`.
- **Luồng chính:**
  1. Actor mở `/contests` để xem các cuộc thi và chọn một cuộc thi (`/contests/:id`).
  2. Form nộp bài tự điều chỉnh theo `ContestType` (`RECIPE` cần `Ingredients` & `CookingProcedure`; `TIP` cần `TipContent`).
  3. Guest nhập `GuestName` & `GuestEmail`; Member được hệ thống gắn tự động `UserId`.
  4. Server kiểm tra thời hạn, trạng thái hoạt động và lưu `ContestEntry`.
- **Luồng thay thế / Ngoại lệ:**
  - Cuộc thi chưa mở/đã đóng hoặc không tồn tại → từ chối.
  - Thiếu trường nội dung theo `ContestType` hoặc Guest thiếu email hợp lệ → `HTTP 400`.
- **Điều kiện sau:** Bài dự thi được lưu và liên kết đúng `ContestId`; Guest không cần tạo tài khoản.

### UC-CON-03 — Xem bài cộng đồng & bình chọn

- **Mục tiêu:** Cho phép cộng đồng xem các bài dự thi công khai và bình chọn công bằng có chống trùng 2 lớp.
- **Actor chính / phụ:** Chính: Guest, Member · Phụ: Redis (`RedisVoteGuard`).
- **Route UI & API:** UI: `/contests/:id` | API: `GET /api/contests/{id}/community-entries?orderByVotes=...`, `POST /api/contests/entries/{entryId}/vote`.
- **Điều kiện trước:** Cuộc thi đang mở bình chọn (`IsActive` và trong khung `StartDate..EndDate`).
- **Luồng chính:**
  1. Actor xem danh sách bài cộng đồng (có thể sắp xếp theo `VoteCount`).
  2. Actor nhấn Vote cho một bài dự thi (cung cấp email/định danh nếu là Guest).
  3. Server chuẩn hóa `VoterKey` và kiểm tra nhanh qua `RedisVoteGuard`.
  4. Server ghi nhận `ContestVote`, tăng `VoteCount` nguyên tử và trả kết quả.
- **Luồng thay thế / Ngoại lệ:**
  - Vote lặp theo `(ContestEntryId, VoterKey)` → từ chối mà không tăng `VoteCount`.
  - Bài dự thi không tồn tại → `HTTP 404`; cuộc thi đã đóng → từ chối.
- **Điều kiện sau:** Mỗi voter hợp lệ chỉ có tối đa 1 vote/entry; email/IP người bình chọn không hiển thị công khai.
- **Quy tắc đã xác minh:** Chống trùng 2 lớp: `RedisVoteGuard` (timeout 350ms + circuit breaker 5s) kết hợp SQL Filtered Unique Index `(ContestEntryId, VoterKey) WHERE [IsLegacy] = 0`.

### UC-CON-04 — Chọn người thắng & công bố Announcement

- **Mục tiêu:** Admin vinh danh bài dự thi thắng cuộc, đóng cuộc thi và xuất bản thông báo kết quả bất biến.
- **Actor chính / phụ:** Chính: Admin · Phụ: Notification Provider.
- **Route UI & API:** UI: `/admin?tab=contests`, `/admin?tab=announcements`, `/announcements` | API: `PUT /api/contests/entries/{entryId}/winner`; `GET/POST/DELETE /api/announcements`.
- **Điều kiện trước:** Admin đã đăng nhập; cuộc thi và bài dự thi hợp lệ. Include: `UC-AUTH-02`.
- **Luồng chính:**
  1. Admin xem bảng xếp hạng bài dự thi theo số lượt `VoteCount`.
  2. Admin chọn bài thắng cuộc (`PUT /api/contests/entries/{entryId}/winner`).
  3. Hệ thống tự động đánh dấu `IsWinner = true`, đóng cuộc thi (`IsActive = false`), tạo `Announcement` kèm snapshot tên/tiêu đề và ghi outbox `contest.announced`.
  4. Ngoài ra, Admin có thể tạo/xóa `Announcement` chung hoặc vinh danh thủ công tại tab Announcements.
  5. Guest/Member xem công khai tại `/announcements` (`GET /api/announcements`, `/paged`, `/{id}`).
- **Luồng thay thế / Ngoại lệ:**
  - Actor không phải Admin → `HTTP 401`/`403`.
  - `WinnerEntryId` không thuộc `ContestId` đã chọn hoặc không tồn tại → `HTTP 400`/`404`.
- **Điều kiện sau:** Kết quả công bố giữ bản ghi snapshot lịch sử; `WinnerEmail` chỉ lưu nội bộ, không trả ra `AnnouncementDto` công khai.

### UC-COM-01 — Gửi feedback, bình luận & chia sẻ công thức

- **Mục tiêu:** Thu thập đánh giá sao/ý kiến về website hoặc công thức và ghi nhận thống kê chia sẻ theo kênh.
- **Actor chính / phụ:** Chính: Guest, Member · Phụ: Không.
- **Route UI & API:** UI: `/feedback`, `/recipes/:id` | API: `POST /api/feedbacks`, `GET /api/feedbacks/recipe/{id}`, `/rating-summary`; `GET/POST /api/recipes/{id}/comments`; `POST /api/recipes/{id}/share`, `GET /shares`, `/share-counts`.
- **Điều kiện trước:** Không yêu cầu đăng nhập; Guest phải cung cấp `SenderName` và `SenderEmail` khi gửi feedback/bình luận.
- **Luồng chính:**
  1. Actor mở `/feedback` (góp ý chung) hoặc `/recipes/:id` (bình luận & đánh giá công thức).
  2. Nhập `Comment`, `Rating` (1–5 tùy chọn) và `MediaUrl` (HTTPS tùy chọn) rồi gửi.
  3. Khi chia sẻ công thức, client gọi `POST /api/recipes/{id}/share` kèm kênh (`facebook | link | external`).
  4. Community ghi `Feedback`/`ShareLog` và phát outbox (`feedback.submitted`, `recipe.shared`) để Catalog đồng bộ `FeedbackCount`/`ShareCount`.
- **Luồng thay thế / Ngoại lệ:**
  - `Rating` ngoài 1–5 → vi phạm SQL Check Constraint `CK_Feedbacks_Rating` và bị từ chối.
  - `MediaUrl` không phải HTTPS hợp lệ hoặc Guest thiếu tên/email → `HTTP 400`.
- **Điều kiện sau:** API bình luận công khai ẩn hoàn toàn `UserId` và `SenderEmail` để bảo vệ PII; tổng share = `LegacyShareCount + COUNT(ShareLogs)`.

### UC-EXT-01 — Upload Media qua Signed Upload Ticket

- **Mục tiêu:** Tải ảnh/video trực tiếp lên Cloudinary mà không để lộ API secret ở client.
- **Actor chính / phụ:** Chính: Member, Chef, Admin · Phụ: Media Provider (Cloudinary).
- **Route UI & API:** API: `POST /api/media/upload-ticket`, `POST /api/media/upload-ticket/{ticketId}/complete` (Role: `ADMIN,CHEF,MEMBER`).
- **Điều kiện trước:** Đã đăng nhập và dịch vụ Cloudinary được cấu hình. Include: `UC-AUTH-02`.
- **Luồng chính:**
  1. Client gửi yêu cầu xin ticket (`kind: image|video`, `contentType`, `size`).
  2. Media Service kiểm tra MIME & dung lượng, lưu `MediaUploadTicket` (TTL 15 phút) và trả chữ ký upload.
  3. Client tải tệp trực tiếp lên Cloudinary bằng các trường đã ký.
  4. Client gọi endpoint `/complete`; server xác thực chữ ký cố định thời gian (`FixedTimeEquals` `SHA1`/`SHA256`).
  5. Server lưu `SecureUrl`, ghi outbox `media.uploaded` và trả URL công khai an toàn.
- **Luồng thay thế / Ngoại lệ:**
  - Cloudinary chưa cấu hình → `HTTP 503`.
  - Ticket hết hạn (>15 phút) → `HTTP 410 Gone`.
  - Khác owner, MIME không hỗ trợ, kích thước >100 MB hoặc chữ ký sai → `HTTP 400`/`404`.
- **Điều kiện sau:** Chỉ media đã xác thực chữ ký mới được ghi nhận `SecureUrl`; ticket quá hạn >24 giờ được tự động dọn khi tạo ticket mới.
- **Quy tắc đã xác minh:** Image: `image/jpeg`, `image/png`, `image/webp`. Video: `video/mp4`, `video/webm`, `video/quicktime`. Tối đa `100 MB` (`CloudinaryUploadProvider.cs`).

### UC-EXT-02 — Nhận thông báo, Push Token, Broadcast & Lịch định kỳ

- **Mục tiêu:** Theo dõi thông báo đa kênh (In-app, SignalR, FCM Push, Email) và cho phép Admin phát broadcast/lên lịch tự động.
- **Actor chính / phụ:** Chính: Member, Chef, Admin · Phụ: Notification Provider (SignalR / Firebase FCM / SMTP).
- **Route UI & API:** UI: Notification Bell, `/admin?tab=notifications` | API: `GET /api/notifications`, `/summary`, `/unread-count`, `PUT /{id}/read`, `/read-all`; `GET /push-config`; `POST/DELETE /device-tokens`; Admin: `GET /admin/push-status`, `POST /admin/broadcast`, CRUD `/admin/schedules` (`toggle`, `run-now`, `delete`).
- **Điều kiện trước:** Đã đăng nhập (trừ `GET /push-config` công khai). Include: `UC-AUTH-02`.
- **Luồng chính:**
  1. Người dùng mở Notification Center xem danh sách, số lượng chưa đọc và đánh dấu đã đọc (một hoặc tất cả).
  2. Người dùng đăng ký FCM token (`WEB | ANDROID`) khi bật push và hủy token khi đăng xuất.
  3. Admin gửi thông báo broadcast ngay theo nhóm `ALL | VIP | FREE` (tùy chọn gửi kèm email).
  4. Admin tạo/bật/tắt/chạy ngay/xóa lịch gửi định kỳ `DAILY` hoặc `MONTHLY` (bảng `NotificationSchedules`); `RecurringNotificationWorker` tự quét và gửi theo `periodKey`.
- **Luồng thay thế / Ngoại lệ:**
  - Đọc/sửa thông báo của user khác → bị từ chối.
  - `Audience`/`Frequency`/`DayOfMonth`/`TargetUrl` không hợp lệ → `HTTP 400`.
  - Trùng `EventKey` (cùng `periodKey` hoặc RabbitMQ event) → tự động bỏ qua (chống gửi lặp).
- **Điều kiện sau:** Thông báo và token được lưu đúng `UserId`; lịch định kỳ cập nhật `LastTriggeredUtc` sau mỗi lần phát thành công.

### UC-ADM-01 — Quản trị User/Chef, Doanh thu 10%/90% & Kiểm duyệt Feedback

- **Mục tiêu:** Cung cấp công cụ quản trị tài khoản, phân vai trò, theo dõi doanh thu nền tảng và kiểm duyệt phản hồi.
- **Actor chính / phụ:** Chính: Admin · Phụ: Billing / Payment Service.
- **Route UI & API:** UI: `/admin?tab=members`, `/admin?tab=overview`, `/admin?tab=feedback` | API: `GET /api/users/admin`, `PUT /api/users/admin/{id}/role`, `POST /api/users/admin/chefs`, `GET /api/users/admin/revenue`, `GET /api/payments`; `GET /api/feedbacks`, `/paged`, `DELETE /api/feedbacks/{id}`.
- **Điều kiện trước:** Admin đã đăng nhập với Role = `ADMIN`. Include: `UC-AUTH-02`.
- **Luồng chính:**
  1. Admin tìm kiếm/lọc phân trang danh sách tài khoản theo `Role` và trạng thái subscription.
  2. Admin chuyển đổi vai trò `MEMBER <-> CHEF` (`PUT /api/users/admin/{id}/role`) hoặc cấp mới tài khoản `CHEF` không cần thanh toán (`POST /api/users/admin/chefs`).
  3. Admin xem báo cáo tài chính tổng hợp gồm doanh thu gộp, hoa hồng Admin 10% và phần chia Chef 90%.
  4. Admin xem, lọc (`RECIPE | GENERAL`) và xóa phản hồi không phù hợp (`DELETE /api/feedbacks/{id}`).
- **Luồng thay thế / Ngoại lệ:**
  - Member/Chef/Guest truy cập các route/API quản trị → `HTTP 401`/`403` (trang `/admin` trả màn 403 rõ ràng).
  - Admin tự hạ quyền chính mình hoặc tạo Chef trùng email/username → `HTTP 400`/`403`/`409`.
  - Xóa feedback không tồn tại → `HTTP 404`; khi xóa thành công phát outbox `feedback.deleted` để Catalog cập nhật `FeedbackCount`.
- **Điều kiện sau:** Thay đổi vai trò và kiểm duyệt được ghi nhận ngay; sổ cái tài chính hiển thị đầy đủ tỷ lệ chia 10%/90%.
