# E2E-ENTITLE — Hành trình quyền xem nội dung Free/Paid 3 tầng (Redis -> SQL Projection -> Billing HTTP Fallback) & cắt xem trước 30%

- **Service / Tầng tích hợp:** `12-e2e` — Hành trình End-to-End xuyên suốt `Frontend SPA + YARP API Gateway + 8 Microservices + SQL/Redis/RabbitMQ`
- **Chuỗi thành phần tham gia:** `RecipesPage`, `RecipeDetailPage` -> Gateway -> `CatalogEntitlementService` (`RedisCatalogCache` -> `UserEntitlements` -> `BillingEntitlementClient`) & `ContentPreviewSanitizer`
- **Mã nguồn đối chiếu:** `services/catalog/Services/CatalogEntitlementService.cs`, `shared/JamesThew.Shared.Contracts/Helpers/ContentPreviewSanitizer.cs`, `frontend/src/pages/public/RecipeDetailPage.jsx`
- **Fixture & Topo kiểm thử:** 5 persona (Guest, Active Member, Expired Member, Chef, Admin); Tier 0/1/2/3 fallback; fail-closed khi Billing 503 + projection hết hạn; chống cắt đúp 30% (`isContentTruncated=true`); kẹp TTL Redis sát giây hết hạn.
- **Tổng số test case:** **100** (`Critical`: 80 · `Major`: 20 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường Compose tích hợp.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `E2E-ENTITLE-0001` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0001] | Critical | Untested |
| 2 | `E2E-ENTITLE-0002` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0002] | Critical | Untested |
| 3 | `E2E-ENTITLE-0003` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0003] | Critical | Untested |
| 4 | `E2E-ENTITLE-0004` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0004] | Critical | Untested |
| 5 | `E2E-ENTITLE-0005` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0005] | Critical | Untested |
| 6 | `E2E-ENTITLE-0006` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0006] | Critical | Untested |
| 7 | `E2E-ENTITLE-0007` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0007] | Critical | Untested |
| 8 | `E2E-ENTITLE-0008` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0008] | Critical | Untested |
| 9 | `E2E-ENTITLE-0009` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0009] | Critical | Untested |
| 10 | `E2E-ENTITLE-0010` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0010] | Critical | Untested |
| 11 | `E2E-ENTITLE-0011` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0011] | Critical | Untested |
| 12 | `E2E-ENTITLE-0012` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0012] | Critical | Untested |
| 13 | `E2E-ENTITLE-0013` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0013] | Critical | Untested |
| 14 | `E2E-ENTITLE-0014` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0014] | Critical | Untested |
| 15 | `E2E-ENTITLE-0015` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0015] | Critical | Untested |
| 16 | `E2E-ENTITLE-0016` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0016] | Critical | Untested |
| 17 | `E2E-ENTITLE-0017` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0017] | Critical | Untested |
| 18 | `E2E-ENTITLE-0018` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0018] | Critical | Untested |
| 19 | `E2E-ENTITLE-0019` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0019] | Critical | Untested |
| 20 | `E2E-ENTITLE-0020` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0020] | Critical | Untested |
| 21 | `E2E-ENTITLE-0021` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0021] | Critical | Untested |
| 22 | `E2E-ENTITLE-0022` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0022] | Critical | Untested |
| 23 | `E2E-ENTITLE-0023` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0023] | Critical | Untested |
| 24 | `E2E-ENTITLE-0024` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0024] | Critical | Untested |
| 25 | `E2E-ENTITLE-0025` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0025] | Critical | Untested |
| 26 | `E2E-ENTITLE-0026` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0026] | Critical | Untested |
| 27 | `E2E-ENTITLE-0027` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0027] | Critical | Untested |
| 28 | `E2E-ENTITLE-0028` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0028] | Critical | Untested |
| 29 | `E2E-ENTITLE-0029` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0029] | Critical | Untested |
| 30 | `E2E-ENTITLE-0030` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0030] | Critical | Untested |
| 31 | `E2E-ENTITLE-0031` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0031] | Major | Untested |
| 32 | `E2E-ENTITLE-0032` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0032] | Major | Untested |
| 33 | `E2E-ENTITLE-0033` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0033] | Major | Untested |
| 34 | `E2E-ENTITLE-0034` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0034] | Major | Untested |
| 35 | `E2E-ENTITLE-0035` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0035] | Major | Untested |
| 36 | `E2E-ENTITLE-0036` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0036] | Critical | Untested |
| 37 | `E2E-ENTITLE-0037` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0037] | Critical | Untested |
| 38 | `E2E-ENTITLE-0038` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0038] | Critical | Untested |
| 39 | `E2E-ENTITLE-0039` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0039] | Critical | Untested |
| 40 | `E2E-ENTITLE-0040` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0040] | Critical | Untested |
| 41 | `E2E-ENTITLE-0041` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0041] | Critical | Untested |
| 42 | `E2E-ENTITLE-0042` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0042] | Critical | Untested |
| 43 | `E2E-ENTITLE-0043` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0043] | Critical | Untested |
| 44 | `E2E-ENTITLE-0044` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0044] | Critical | Untested |
| 45 | `E2E-ENTITLE-0045` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0045] | Critical | Untested |
| 46 | `E2E-ENTITLE-0046` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0046] | Critical | Untested |
| 47 | `E2E-ENTITLE-0047` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0047] | Critical | Untested |
| 48 | `E2E-ENTITLE-0048` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0048] | Critical | Untested |
| 49 | `E2E-ENTITLE-0049` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0049] | Critical | Untested |
| 50 | `E2E-ENTITLE-0050` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0050] | Critical | Untested |
| 51 | `E2E-ENTITLE-0051` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0051] | Critical | Untested |
| 52 | `E2E-ENTITLE-0052` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0052] | Critical | Untested |
| 53 | `E2E-ENTITLE-0053` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0053] | Critical | Untested |
| 54 | `E2E-ENTITLE-0054` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0054] | Critical | Untested |
| 55 | `E2E-ENTITLE-0055` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0055] | Critical | Untested |
| 56 | `E2E-ENTITLE-0056` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0056] | Critical | Untested |
| 57 | `E2E-ENTITLE-0057` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0057] | Critical | Untested |
| 58 | `E2E-ENTITLE-0058` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0058] | Critical | Untested |
| 59 | `E2E-ENTITLE-0059` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0059] | Critical | Untested |
| 60 | `E2E-ENTITLE-0060` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0060] | Critical | Untested |
| 61 | `E2E-ENTITLE-0061` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0061] | Critical | Untested |
| 62 | `E2E-ENTITLE-0062` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0062] | Critical | Untested |
| 63 | `E2E-ENTITLE-0063` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0063] | Critical | Untested |
| 64 | `E2E-ENTITLE-0064` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0064] | Critical | Untested |
| 65 | `E2E-ENTITLE-0065` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0065] | Critical | Untested |
| 66 | `E2E-ENTITLE-0066` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0066] | Major | Untested |
| 67 | `E2E-ENTITLE-0067` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0067] | Major | Untested |
| 68 | `E2E-ENTITLE-0068` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0068] | Major | Untested |
| 69 | `E2E-ENTITLE-0069` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0069] | Major | Untested |
| 70 | `E2E-ENTITLE-0070` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0070] | Major | Untested |
| 71 | `E2E-ENTITLE-0071` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0071] | Critical | Untested |
| 72 | `E2E-ENTITLE-0072` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0072] | Critical | Untested |
| 73 | `E2E-ENTITLE-0073` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0073] | Critical | Untested |
| 74 | `E2E-ENTITLE-0074` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0074] | Critical | Untested |
| 75 | `E2E-ENTITLE-0075` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0075] | Critical | Untested |
| 76 | `E2E-ENTITLE-0076` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0076] | Major | Untested |
| 77 | `E2E-ENTITLE-0077` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0077] | Major | Untested |
| 78 | `E2E-ENTITLE-0078` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0078] | Major | Untested |
| 79 | `E2E-ENTITLE-0079` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0079] | Major | Untested |
| 80 | `E2E-ENTITLE-0080` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0080] | Major | Untested |
| 81 | `E2E-ENTITLE-0081` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0081] | Critical | Untested |
| 82 | `E2E-ENTITLE-0082` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0082] | Critical | Untested |
| 83 | `E2E-ENTITLE-0083` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0083] | Critical | Untested |
| 84 | `E2E-ENTITLE-0084` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0084] | Critical | Untested |
| 85 | `E2E-ENTITLE-0085` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0085] | Critical | Untested |
| 86 | `E2E-ENTITLE-0086` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0086] | Major | Untested |
| 87 | `E2E-ENTITLE-0087` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0087] | Major | Untested |
| 88 | `E2E-ENTITLE-0088` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0088] | Major | Untested |
| 89 | `E2E-ENTITLE-0089` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0089] | Major | Untested |
| 90 | `E2E-ENTITLE-0090` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0090] | Major | Untested |
| 91 | `E2E-ENTITLE-0091` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0091] | Critical | Untested |
| 92 | `E2E-ENTITLE-0092` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0092] | Critical | Untested |
| 93 | `E2E-ENTITLE-0093` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0093] | Critical | Untested |
| 94 | `E2E-ENTITLE-0094` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0094] | Critical | Untested |
| 95 | `E2E-ENTITLE-0095` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0095] | Critical | Untested |
| 96 | `E2E-ENTITLE-0096` | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0096] | Critical | Untested |
| 97 | `E2E-ENTITLE-0097` | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0097] | Critical | Untested |
| 98 | `E2E-ENTITLE-0098` | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0098] | Critical | Untested |
| 99 | `E2E-ENTITLE-0099` | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0099] | Critical | Untested |
| 100 | `E2E-ENTITLE-0100` | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0100] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. E2E-ENTITLE-0001 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0001 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng (recipeId=501 (IsFree=true)) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); recipeId=501 (IsFree=true) |
| 8 | **Kết quả mong đợi** | Catalog trả AccessLevel='FULL', IsContentTruncated=false; UI render đủ 100% nguyên liệu, bước làm và video nhúng, không hiện PreviewGateCard. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 2. E2E-ENTITLE-0002 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0002 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng (recipeId=501 (IsFree=true)) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); recipeId=501 (IsFree=true) |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Catalog trả AccessLevel='FULL', IsContentTruncated=false; UI render đủ 100% nguyên liệu, bước làm và video nhúng, không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 3. E2E-ENTITLE-0003 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0003 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng (recipeId=501 (IsFree=true)) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); recipeId=501 (IsFree=true) |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Catalog trả AccessLevel='FULL', IsContentTruncated=false; UI render đủ 100% nguyên liệu, bước làm và video nhúng, không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 4. E2E-ENTITLE-0004 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0004 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng (recipeId=501 (IsFree=true)) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); recipeId=501 (IsFree=true) |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Catalog trả AccessLevel='FULL', IsContentTruncated=false; UI render đủ 100% nguyên liệu, bước làm và video nhúng, không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 5. E2E-ENTITLE-0005 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0005 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng [E2E-ENTITLE-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Đọc công thức Miễn phí (`IsFree=true`) trên `/recipes` và `/recipes/501`: hiển thị 100% nguyên liệu, quy trình và video cho mọi đối tượng (recipeId=501 (IsFree=true)) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); recipeId=501 (IsFree=true) |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Catalog trả AccessLevel='FULL', IsContentTruncated=false; UI render đủ 100% nguyên liệu, bước làm và video nhúng, không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 6. E2E-ENTITLE-0006 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0006 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng (recipeId=502 (IsFree=false, 10 nguyên liệu, 10 bước nấu, có videoUrl)) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); recipeId=502 (IsFree=false, 10 nguyên liệu, 10 bước nấu, có videoUrl) |
| 8 | **Kết quả mong đợi** | Guest & Expired Member chỉ nhận 30% (3 nguyên liệu, 3 bước, IsContentTruncated=true, video bị khóa thành RecipeLockedStream + PreviewGateCard); Active Member, CHEF và ADMIN nhận 100% nội dung và xem được video. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 7. E2E-ENTITLE-0007 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0007 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng (recipeId=502 (IsFree=false, 10 nguyên liệu, 10 bước nấu, có videoUrl)) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); recipeId=502 (IsFree=false, 10 nguyên liệu, 10 bước nấu, có videoUrl) |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Guest & Expired Member chỉ nhận 30% (3 nguyên liệu, 3 bước, IsContentTruncated=true, video bị khóa thành RecipeLockedStream + PreviewGateCard); Active Member, CHEF và ADMIN nhận 100% nội dung và xem được video. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 8. E2E-ENTITLE-0008 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0008 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng (recipeId=502 (IsFree=false, 10 nguyên liệu, 10 bước nấu, có videoUrl)) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); recipeId=502 (IsFree=false, 10 nguyên liệu, 10 bước nấu, có videoUrl) |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Guest & Expired Member chỉ nhận 30% (3 nguyên liệu, 3 bước, IsContentTruncated=true, video bị khóa thành RecipeLockedStream + PreviewGateCard); Active Member, CHEF và ADMIN nhận 100% nội dung và xem được video. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 9. E2E-ENTITLE-0009 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0009 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng (recipeId=502 (IsFree=false, 10 nguyên liệu, 10 bước nấu, có videoUrl)) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); recipeId=502 (IsFree=false, 10 nguyên liệu, 10 bước nấu, có videoUrl) |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Guest & Expired Member chỉ nhận 30% (3 nguyên liệu, 3 bước, IsContentTruncated=true, video bị khóa thành RecipeLockedStream + PreviewGateCard); Active Member, CHEF và ADMIN nhận 100% nội dung và xem được video. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 10. E2E-ENTITLE-0010 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0010 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng [E2E-ENTITLE-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Đọc công thức Trả phí (`IsFree=false`) trên `/recipes/502`: kiểm tra chính xác quyền 30% PREVIEW vs 100% FULL theo từng đối tượng (recipeId=502 (IsFree=false, 10 nguyên liệu, 10 bước nấu, có videoUrl)) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); recipeId=502 (IsFree=false, 10 nguyên liệu, 10 bước nấu, có videoUrl) |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Guest & Expired Member chỉ nhận 30% (3 nguyên liệu, 3 bước, IsContentTruncated=true, video bị khóa thành RecipeLockedStream + PreviewGateCard); Active Member, CHEF và ADMIN nhận 100% nội dung và xem được video. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 11. E2E-ENTITLE-0011 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0011 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) (Catalog trả AccessLevel='PREVIEW', IsContentTruncated=true với 3/10 nguyên liệu) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Catalog trả AccessLevel='PREVIEW', IsContentTruncated=true với 3/10 nguyên liệu |
| 8 | **Kết quả mong đợi** | RecipeDetailPage kiểm tra `shouldClientTruncate = isPreview && !recipe.isContentTruncated` -> bằng `false`, giữ nguyên đúng 3 nguyên liệu server trả thay vì cắt tiếp còn 1! Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 12. E2E-ENTITLE-0012 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0012 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) (Catalog trả AccessLevel='PREVIEW', IsContentTruncated=true với 3/10 nguyên liệu) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Catalog trả AccessLevel='PREVIEW', IsContentTruncated=true với 3/10 nguyên liệu |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend)': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): RecipeDetailPage kiểm tra `shouldClientTruncate = isPreview && !recipe.isContentTruncated` -> bằng `false`, giữ nguyên đúng 3 nguyên liệu server trả thay vì cắt tiếp còn 1! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 13. E2E-ENTITLE-0013 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0013 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) (Catalog trả AccessLevel='PREVIEW', IsContentTruncated=true với 3/10 nguyên liệu) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Catalog trả AccessLevel='PREVIEW', IsContentTruncated=true với 3/10 nguyên liệu |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend)': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: RecipeDetailPage kiểm tra `shouldClientTruncate = isPreview && !recipe.isContentTruncated` -> bằng `false`, giữ nguyên đúng 3 nguyên liệu server trả thay vì cắt tiếp còn 1! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 14. E2E-ENTITLE-0014 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0014 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) (Catalog trả AccessLevel='PREVIEW', IsContentTruncated=true với 3/10 nguyên liệu) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Catalog trả AccessLevel='PREVIEW', IsContentTruncated=true với 3/10 nguyên liệu |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend)': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: RecipeDetailPage kiểm tra `shouldClientTruncate = isPreview && !recipe.isContentTruncated` -> bằng `false`, giữ nguyên đúng 3 nguyên liệu server trả thay vì cắt tiếp còn 1! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 15. E2E-ENTITLE-0015 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0015 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) [E2E-ENTITLE-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Chống cắt đúp 30% hai lần (Double-Truncation Prevention) giữa `ContentPreviewSanitizer` (backend) và `buildHalfPreview` (frontend) (Catalog trả AccessLevel='PREVIEW', IsContentTruncated=true với 3/10 nguyên liệu) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Catalog trả AccessLevel='PREVIEW', IsContentTruncated=true với 3/10 nguyên liệu |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: RecipeDetailPage kiểm tra `shouldClientTruncate = isPreview && !recipe.isContentTruncated` -> bằng `false`, giữ nguyên đúng 3 nguyên liệu server trả thay vì cắt tiếp còn 1! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 16. E2E-ENTITLE-0016 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0016 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập (GET /api/recipes?page=1&pageSize=12) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); GET /api/recipes?page=1&pageSize=12 |
| 8 | **Kết quả mong đợi** | Guest thấy cả thẻ Free lẫn thẻ Members (ở chế độ Preview có badge khóa); nội dung thân bài trả phí trong payload danh sách đã được cắt an toàn không lộ toàn văn trong Network tab. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 17. E2E-ENTITLE-0017 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0017 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập (GET /api/recipes?page=1&pageSize=12) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); GET /api/recipes?page=1&pageSize=12 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Guest thấy cả thẻ Free lẫn thẻ Members (ở chế độ Preview có badge khóa); nội dung thân bài trả phí trong payload danh sách đã được cắt an toàn không lộ toàn văn trong Network tab. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 18. E2E-ENTITLE-0018 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0018 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập (GET /api/recipes?page=1&pageSize=12) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); GET /api/recipes?page=1&pageSize=12 |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Guest thấy cả thẻ Free lẫn thẻ Members (ở chế độ Preview có badge khóa); nội dung thân bài trả phí trong payload danh sách đã được cắt an toàn không lộ toàn văn trong Network tab. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 19. E2E-ENTITLE-0019 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0019 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập (GET /api/recipes?page=1&pageSize=12) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); GET /api/recipes?page=1&pageSize=12 |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Guest thấy cả thẻ Free lẫn thẻ Members (ở chế độ Preview có badge khóa); nội dung thân bài trả phí trong payload danh sách đã được cắt an toàn không lộ toàn văn trong Network tab. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 20. E2E-ENTITLE-0020 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0020 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập [E2E-ENTITLE-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Đọc danh sách `/recipes` với `includePreviews=true` cho Guest vs không gửi `includePreviews` cho User đã đăng nhập (GET /api/recipes?page=1&pageSize=12) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); GET /api/recipes?page=1&pageSize=12 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Guest thấy cả thẻ Free lẫn thẻ Members (ở chế độ Preview có badge khóa); nội dung thân bài trả phí trong payload danh sách đã được cắt an toàn không lộ toàn văn trong Network tab. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 21. E2E-ENTITLE-0021 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0021 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) (GET /api/tips -> click mở Tip Paid) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); GET /api/tips -> click mở Tip Paid |
| 8 | **Kết quả mong đợi** | Guest & Expired Member chỉ thấy 30% văn bản mẹo kèm PreviewGateCard; Active Member, CHEF, ADMIN đọc toàn văn 100%. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 22. E2E-ENTITLE-0022 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0022 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) (GET /api/tips -> click mở Tip Paid) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); GET /api/tips -> click mở Tip Paid |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`)': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Guest & Expired Member chỉ thấy 30% văn bản mẹo kèm PreviewGateCard; Active Member, CHEF, ADMIN đọc toàn văn 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 23. E2E-ENTITLE-0023 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0023 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) (GET /api/tips -> click mở Tip Paid) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); GET /api/tips -> click mở Tip Paid |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`)': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Guest & Expired Member chỉ thấy 30% văn bản mẹo kèm PreviewGateCard; Active Member, CHEF, ADMIN đọc toàn văn 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 24. E2E-ENTITLE-0024 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0024 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) (GET /api/tips -> click mở Tip Paid) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); GET /api/tips -> click mở Tip Paid |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`)': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Guest & Expired Member chỉ thấy 30% văn bản mẹo kèm PreviewGateCard; Active Member, CHEF, ADMIN đọc toàn văn 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 25. E2E-ENTITLE-0025 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0025 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) [E2E-ENTITLE-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Đọc trang `/tips` và mở modal chi tiết mẹo Free vs Paid (`IsFree=false`) (GET /api/tips -> click mở Tip Paid) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); GET /api/tips -> click mở Tip Paid |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Guest & Expired Member chỉ thấy 30% văn bản mẹo kèm PreviewGateCard; Active Member, CHEF, ADMIN đọc toàn văn 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 26. E2E-ENTITLE-0026 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0026 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí (CatalogEntitlementService.GetAccessAsync: if (actor.IsAdmin \|\| actor.IsChef) return Active) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); CatalogEntitlementService.GetAccessAsync: if (actor.IsAdmin \|\| actor.IsChef) return Active |
| 8 | **Kết quả mong đợi** | ADMIN và CHEF mở mọi bài Paid ngay cả khi Redis trống và `billing-service` đang bảo trì! Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 27. E2E-ENTITLE-0027 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0027 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí (CatalogEntitlementService.GetAccessAsync: if (actor.IsAdmin \|\| actor.IsChef) return Active) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); CatalogEntitlementService.GetAccessAsync: if (actor.IsAdmin \|\| actor.IsChef) return Active |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): ADMIN và CHEF mở mọi bài Paid ngay cả khi Redis trống và `billing-service` đang bảo trì! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 28. E2E-ENTITLE-0028 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0028 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí (CatalogEntitlementService.GetAccessAsync: if (actor.IsAdmin \|\| actor.IsChef) return Active) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); CatalogEntitlementService.GetAccessAsync: if (actor.IsAdmin \|\| actor.IsChef) return Active |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: ADMIN và CHEF mở mọi bài Paid ngay cả khi Redis trống và `billing-service` đang bảo trì! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 29. E2E-ENTITLE-0029 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0029 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí (CatalogEntitlementService.GetAccessAsync: if (actor.IsAdmin \|\| actor.IsChef) return Active) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); CatalogEntitlementService.GetAccessAsync: if (actor.IsAdmin \|\| actor.IsChef) return Active |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: ADMIN và CHEF mở mọi bài Paid ngay cả khi Redis trống và `billing-service` đang bảo trì! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 30. E2E-ENTITLE-0030 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0030 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí [E2E-ENTITLE-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Tier 0 Entitlement: Vai trò `ADMIN` và `CHEF` luôn được cấp `SubscriptionAccess.Active` tức thì mà không cần bản ghi gói trả phí (CatalogEntitlementService.GetAccessAsync: if (actor.IsAdmin \|\| actor.IsChef) return Active) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); CatalogEntitlementService.GetAccessAsync: if (actor.IsAdmin \|\| actor.IsChef) return Active |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: ADMIN và CHEF mở mọi bài Paid ngay cả khi Redis trống và `billing-service` đang bảo trì! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 31. E2E-ENTITLE-0031 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0031 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP (Key Redis `catalog:entitlement:{userId}` đang có `IsActive=true, EndDateUtc > UtcNow`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Key Redis `catalog:entitlement:{userId}` đang có `IsActive=true, EndDateUtc > UtcNow` |
| 8 | **Kết quả mong đợi** | Catalog phục vụ bài Paid ngay từ Redis; bộ đếm HTTP request sang `billing-service:5002` bằng 0. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 32. E2E-ENTITLE-0032 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0032 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP (Key Redis `catalog:entitlement:{userId}` đang có `IsActive=true, EndDateUtc > UtcNow`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Key Redis `catalog:entitlement:{userId}` đang có `IsActive=true, EndDateUtc > UtcNow` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Catalog phục vụ bài Paid ngay từ Redis; bộ đếm HTTP request sang `billing-service:5002` bằng 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 33. E2E-ENTITLE-0033 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0033 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP (Key Redis `catalog:entitlement:{userId}` đang có `IsActive=true, EndDateUtc > UtcNow`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Key Redis `catalog:entitlement:{userId}` đang có `IsActive=true, EndDateUtc > UtcNow` |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Catalog phục vụ bài Paid ngay từ Redis; bộ đếm HTTP request sang `billing-service:5002` bằng 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 34. E2E-ENTITLE-0034 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0034 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP (Key Redis `catalog:entitlement:{userId}` đang có `IsActive=true, EndDateUtc > UtcNow`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Key Redis `catalog:entitlement:{userId}` đang có `IsActive=true, EndDateUtc > UtcNow` |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Catalog phục vụ bài Paid ngay từ Redis; bộ đếm HTTP request sang `billing-service:5002` bằng 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 35. E2E-ENTITLE-0035 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0035 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP [E2E-ENTITLE-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Tier 1 Entitlement (Redis Warm Hit): Quyền truy cập được đọc từ `catalog:entitlement:{userId}` trong < 5ms không cần gọi Billing HTTP (Key Redis `catalog:entitlement:{userId}` đang có `IsActive=true, EndDateUtc > UtcNow`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Key Redis `catalog:entitlement:{userId}` đang có `IsActive=true, EndDateUtc > UtcNow` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Catalog phục vụ bài Paid ngay từ Redis; bộ đếm HTTP request sang `billing-service:5002` bằng 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 36. E2E-ENTITLE-0036 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0036 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ (FLUSHDB Redis; bảng UserEntitlements có IsActive=true) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); FLUSHDB Redis; bảng UserEntitlements có IsActive=true |
| 8 | **Kết quả mong đợi** | Catalog đọc từ SQL projection, tự nạp lại Redis với TTL `Math.Clamp(remainingSeconds, 1, 60)`, trả nội dung FULL mà không cần gọi sang `billing-service`. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 37. E2E-ENTITLE-0037 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0037 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ (FLUSHDB Redis; bảng UserEntitlements có IsActive=true) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); FLUSHDB Redis; bảng UserEntitlements có IsActive=true |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Catalog đọc từ SQL projection, tự nạp lại Redis với TTL `Math.Clamp(remainingSeconds, 1, 60)`, trả nội dung FULL mà không cần gọi sang `billing-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 38. E2E-ENTITLE-0038 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0038 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ (FLUSHDB Redis; bảng UserEntitlements có IsActive=true) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); FLUSHDB Redis; bảng UserEntitlements có IsActive=true |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Catalog đọc từ SQL projection, tự nạp lại Redis với TTL `Math.Clamp(remainingSeconds, 1, 60)`, trả nội dung FULL mà không cần gọi sang `billing-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 39. E2E-ENTITLE-0039 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0039 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ (FLUSHDB Redis; bảng UserEntitlements có IsActive=true) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); FLUSHDB Redis; bảng UserEntitlements có IsActive=true |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Catalog đọc từ SQL projection, tự nạp lại Redis với TTL `Math.Clamp(remainingSeconds, 1, 60)`, trả nội dung FULL mà không cần gọi sang `billing-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 40. E2E-ENTITLE-0040 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0040 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ [E2E-ENTITLE-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Tier 2 Entitlement (SQL Projection Hit & Redis Repopulation): Redis bị xóa trắng nhưng `CatalogDbContext.UserEntitlements` có bản ghi hợp lệ (FLUSHDB Redis; bảng UserEntitlements có IsActive=true) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); FLUSHDB Redis; bảng UserEntitlements có IsActive=true |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Catalog đọc từ SQL projection, tự nạp lại Redis với TTL `Math.Clamp(remainingSeconds, 1, 60)`, trả nội dung FULL mà không cần gọi sang `billing-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 41. E2E-ENTITLE-0041 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0041 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` (Tạm dừng consumer CatalogSyncQueue -> User vừa mua gói mở ngay /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Tạm dừng consumer CatalogSyncQueue -> User vừa mua gói mở ngay /recipes/502 |
| 8 | **Kết quả mong đợi** | BillingEntitlementClient chuyển tiếp Authorization header sang `billing-service:5002`, xác nhận gói Active và trả nội dung FULL ngay lập tức (zero eventual-consistency UX lag!). Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 42. E2E-ENTITLE-0042 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0042 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` (Tạm dừng consumer CatalogSyncQueue -> User vừa mua gói mở ngay /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Tạm dừng consumer CatalogSyncQueue -> User vừa mua gói mở ngay /recipes/502 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002`': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): BillingEntitlementClient chuyển tiếp Authorization header sang `billing-service:5002`, xác nhận gói Active và trả nội dung FULL ngay lập tức (zero eventual-consistency UX lag!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 43. E2E-ENTITLE-0043 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0043 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` (Tạm dừng consumer CatalogSyncQueue -> User vừa mua gói mở ngay /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Tạm dừng consumer CatalogSyncQueue -> User vừa mua gói mở ngay /recipes/502 |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002`': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: BillingEntitlementClient chuyển tiếp Authorization header sang `billing-service:5002`, xác nhận gói Active và trả nội dung FULL ngay lập tức (zero eventual-consistency UX lag!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 44. E2E-ENTITLE-0044 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0044 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` (Tạm dừng consumer CatalogSyncQueue -> User vừa mua gói mở ngay /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Tạm dừng consumer CatalogSyncQueue -> User vừa mua gói mở ngay /recipes/502 |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002`': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: BillingEntitlementClient chuyển tiếp Authorization header sang `billing-service:5002`, xác nhận gói Active và trả nội dung FULL ngay lập tức (zero eventual-consistency UX lag!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 45. E2E-ENTITLE-0045 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0045 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` [E2E-ENTITLE-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Tier 3 Entitlement (Billing HTTP Fallback): Cả Redis và SQL projection đều chưa có (độ trễ RabbitMQ) -> gọi trực tiếp `billing-service:5002` (Tạm dừng consumer CatalogSyncQueue -> User vừa mua gói mở ngay /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Tạm dừng consumer CatalogSyncQueue -> User vừa mua gói mở ngay /recipes/502 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: BillingEntitlementClient chuyển tiếp Authorization header sang `billing-service:5002`, xác nhận gói Active và trả nội dung FULL ngay lập tức (zero eventual-consistency UX lag!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 46. E2E-ENTITLE-0046 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0046 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) (Dừng container billing-service; User có projection hết hạn mở /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Dừng container billing-service; User có projection hết hạn mở /recipes/502 |
| 8 | **Kết quả mong đợi** | CatalogEntitlementService trả `SubscriptionAccess.Inactive` (tuyệt đối KHÔNG mở khóa nhầm nội dung trả phí khi Billing lỗi!). Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 47. E2E-ENTITLE-0047 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0047 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) (Dừng container billing-service; User có projection hết hạn mở /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Dừng container billing-service; User có projection hết hạn mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`)': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): CatalogEntitlementService trả `SubscriptionAccess.Inactive` (tuyệt đối KHÔNG mở khóa nhầm nội dung trả phí khi Billing lỗi!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 48. E2E-ENTITLE-0048 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0048 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) (Dừng container billing-service; User có projection hết hạn mở /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Dừng container billing-service; User có projection hết hạn mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`)': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: CatalogEntitlementService trả `SubscriptionAccess.Inactive` (tuyệt đối KHÔNG mở khóa nhầm nội dung trả phí khi Billing lỗi!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 49. E2E-ENTITLE-0049 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0049 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) (Dừng container billing-service; User có projection hết hạn mở /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Dừng container billing-service; User có projection hết hạn mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`)': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: CatalogEntitlementService trả `SubscriptionAccess.Inactive` (tuyệt đối KHÔNG mở khóa nhầm nội dung trả phí khi Billing lỗi!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 50. E2E-ENTITLE-0050 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0050 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) [E2E-ENTITLE-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Fail-Closed Security khi cả `billing-service` bị sập (503/timeout) VÀ projection cục bộ báo đã hết hạn (`EndDateUtc <= UtcNow`) (Dừng container billing-service; User có projection hết hạn mở /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Dừng container billing-service; User có projection hết hạn mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: CatalogEntitlementService trả `SubscriptionAccess.Inactive` (tuyệt đối KHÔNG mở khóa nhầm nội dung trả phí khi Billing lỗi!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 51. E2E-ENTITLE-0051 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0051 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ (Dừng container billing-service; FLUSHDB Redis; User mới chưa đồng bộ mở /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Dừng container billing-service; FLUSHDB Redis; User mới chưa đồng bộ mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Hệ thống xử lý `SubscriptionAccess.Unavailable` an toàn (trả preview hoặc thông báo dịch vụ kiểm tra quyền tạm bận), không bao giờ rò rỉ toàn văn Paid. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 52. E2E-ENTITLE-0052 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0052 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ (Dừng container billing-service; FLUSHDB Redis; User mới chưa đồng bộ mở /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Dừng container billing-service; FLUSHDB Redis; User mới chưa đồng bộ mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Hệ thống xử lý `SubscriptionAccess.Unavailable` an toàn (trả preview hoặc thông báo dịch vụ kiểm tra quyền tạm bận), không bao giờ rò rỉ toàn văn Paid. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 53. E2E-ENTITLE-0053 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0053 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ (Dừng container billing-service; FLUSHDB Redis; User mới chưa đồng bộ mở /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Dừng container billing-service; FLUSHDB Redis; User mới chưa đồng bộ mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Hệ thống xử lý `SubscriptionAccess.Unavailable` an toàn (trả preview hoặc thông báo dịch vụ kiểm tra quyền tạm bận), không bao giờ rò rỉ toàn văn Paid. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 54. E2E-ENTITLE-0054 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0054 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ (Dừng container billing-service; FLUSHDB Redis; User mới chưa đồng bộ mở /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Dừng container billing-service; FLUSHDB Redis; User mới chưa đồng bộ mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Hệ thống xử lý `SubscriptionAccess.Unavailable` an toàn (trả preview hoặc thông báo dịch vụ kiểm tra quyền tạm bận), không bao giờ rò rỉ toàn văn Paid. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 55. E2E-ENTITLE-0055 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0055 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ [E2E-ENTITLE-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Fail-Safe khi `billing-service` bị sập đối với user hoàn toàn chưa có projection cục bộ (Dừng container billing-service; FLUSHDB Redis; User mới chưa đồng bộ mở /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Dừng container billing-service; FLUSHDB Redis; User mới chưa đồng bộ mở /recipes/502 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Hệ thống xử lý `SubscriptionAccess.Unavailable` an toàn (trả preview hoặc thông báo dịch vụ kiểm tra quyền tạm bận), không bao giờ rò rỉ toàn văn Paid. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 56. E2E-ENTITLE-0056 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0056 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid (Billing phát sự kiện `subscription.expired` qua RabbitMQ) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Billing phát sự kiện `subscription.expired` qua RabbitMQ |
| 8 | **Kết quả mong đợi** | CatalogSyncConsumerWorker cập nhật `UserEntitlements.IsActive = false` và ghi đè cache Redis `IsActive = false`; lần tải `/recipes/502` kế tiếp lập tức khóa về chế độ 30% PREVIEW. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 57. E2E-ENTITLE-0057 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0057 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid (Billing phát sự kiện `subscription.expired` qua RabbitMQ) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Billing phát sự kiện `subscription.expired` qua RabbitMQ |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): CatalogSyncConsumerWorker cập nhật `UserEntitlements.IsActive = false` và ghi đè cache Redis `IsActive = false`; lần tải `/recipes/502` kế tiếp lập tức khóa về chế độ 30% PREVIEW. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 58. E2E-ENTITLE-0058 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0058 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid (Billing phát sự kiện `subscription.expired` qua RabbitMQ) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Billing phát sự kiện `subscription.expired` qua RabbitMQ |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: CatalogSyncConsumerWorker cập nhật `UserEntitlements.IsActive = false` và ghi đè cache Redis `IsActive = false`; lần tải `/recipes/502` kế tiếp lập tức khóa về chế độ 30% PREVIEW. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 59. E2E-ENTITLE-0059 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0059 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid (Billing phát sự kiện `subscription.expired` qua RabbitMQ) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Billing phát sự kiện `subscription.expired` qua RabbitMQ |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: CatalogSyncConsumerWorker cập nhật `UserEntitlements.IsActive = false` và ghi đè cache Redis `IsActive = false`; lần tải `/recipes/502` kế tiếp lập tức khóa về chế độ 30% PREVIEW. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 60. E2E-ENTITLE-0060 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0060 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid [E2E-ENTITLE-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Chuyển trạng thái tự động khi gói hết hạn: Worker Billing phát `subscription.expired` -> Catalog thu hồi quyền xem Paid (Billing phát sự kiện `subscription.expired` qua RabbitMQ) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Billing phát sự kiện `subscription.expired` qua RabbitMQ |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: CatalogSyncConsumerWorker cập nhật `UserEntitlements.IsActive = false` và ghi đè cache Redis `IsActive = false`; lần tải `/recipes/502` kế tiếp lập tức khóa về chế độ 30% PREVIEW. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 61. E2E-ENTITLE-0061 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0061 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) (Gói hội viên chỉ còn hiệu lực đúng 8 giây nữa) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Gói hội viên chỉ còn hiệu lực đúng 8 giây nữa |
| 8 | **Kết quả mong đợi** | Catalog chỉ cache quyền Active trong 8 giây (thay vì 60 giây); sau giây thứ 9 người dùng không thể tiếp tục đọc chùa nội dung Paid từ cache cũ! Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 62. E2E-ENTITLE-0062 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0062 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) (Gói hội viên chỉ còn hiệu lực đúng 8 giây nữa) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Gói hội viên chỉ còn hiệu lực đúng 8 giây nữa |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`)': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Catalog chỉ cache quyền Active trong 8 giây (thay vì 60 giây); sau giây thứ 9 người dùng không thể tiếp tục đọc chùa nội dung Paid từ cache cũ! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 63. E2E-ENTITLE-0063 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0063 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) (Gói hội viên chỉ còn hiệu lực đúng 8 giây nữa) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Gói hội viên chỉ còn hiệu lực đúng 8 giây nữa |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`)': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Catalog chỉ cache quyền Active trong 8 giây (thay vì 60 giây); sau giây thứ 9 người dùng không thể tiếp tục đọc chùa nội dung Paid từ cache cũ! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 64. E2E-ENTITLE-0064 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0064 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) (Gói hội viên chỉ còn hiệu lực đúng 8 giây nữa) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Gói hội viên chỉ còn hiệu lực đúng 8 giây nữa |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`)': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Catalog chỉ cache quyền Active trong 8 giây (thay vì 60 giây); sau giây thứ 9 người dùng không thể tiếp tục đọc chùa nội dung Paid từ cache cũ! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 65. E2E-ENTITLE-0065 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0065 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) [E2E-ENTITLE-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Kẹp TTL Redis thông minh sát giây hết hạn gói (`Math.Clamp((EndDateUtc - now).TotalSeconds, 1, 60)`) (Gói hội viên chỉ còn hiệu lực đúng 8 giây nữa) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Gói hội viên chỉ còn hiệu lực đúng 8 giây nữa |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Catalog chỉ cache quyền Active trong 8 giây (thay vì 60 giây); sau giây thứ 9 người dùng không thể tiếp tục đọc chùa nội dung Paid từ cache cũ! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 66. E2E-ENTITLE-0066 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0066 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` (Nguyên liệu Paid: '200g Thịt bò Wagyu (thái lát mỏng, ướp tiêu), 50g Bơ Pháp, ...') qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Nguyên liệu Paid: '200g Thịt bò Wagyu (thái lát mỏng, ướp tiêu), 50g Bơ Pháp, ...' |
| 8 | **Kết quả mong đợi** | Cả backend sanitizer lẫn frontend parser đều giữ nguyên cụm '(thái lát mỏng, ướp tiêu)' không cắt vỡ câu. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 67. E2E-ENTITLE-0067 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0067 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` (Nguyên liệu Paid: '200g Thịt bò Wagyu (thái lát mỏng, ướp tiêu), 50g Bơ Pháp, ...') qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Nguyên liệu Paid: '200g Thịt bò Wagyu (thái lát mỏng, ướp tiêu), 50g Bơ Pháp, ...' |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage`': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Cả backend sanitizer lẫn frontend parser đều giữ nguyên cụm '(thái lát mỏng, ướp tiêu)' không cắt vỡ câu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 68. E2E-ENTITLE-0068 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0068 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` (Nguyên liệu Paid: '200g Thịt bò Wagyu (thái lát mỏng, ướp tiêu), 50g Bơ Pháp, ...') qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Nguyên liệu Paid: '200g Thịt bò Wagyu (thái lát mỏng, ướp tiêu), 50g Bơ Pháp, ...' |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage`': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Cả backend sanitizer lẫn frontend parser đều giữ nguyên cụm '(thái lát mỏng, ướp tiêu)' không cắt vỡ câu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 69. E2E-ENTITLE-0069 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0069 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` (Nguyên liệu Paid: '200g Thịt bò Wagyu (thái lát mỏng, ướp tiêu), 50g Bơ Pháp, ...') qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Nguyên liệu Paid: '200g Thịt bò Wagyu (thái lát mỏng, ướp tiêu), 50g Bơ Pháp, ...' |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage`': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Cả backend sanitizer lẫn frontend parser đều giữ nguyên cụm '(thái lát mỏng, ướp tiêu)' không cắt vỡ câu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 70. E2E-ENTITLE-0070 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0070 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` [E2E-ENTITLE-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Bảo toàn dấu phẩy trong ngoặc đơn nguyên liệu khi cắt 30% từ `catalog-service` lên `RecipeDetailPage` (Nguyên liệu Paid: '200g Thịt bò Wagyu (thái lát mỏng, ướp tiêu), 50g Bơ Pháp, ...') qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Nguyên liệu Paid: '200g Thịt bò Wagyu (thái lát mỏng, ướp tiêu), 50g Bơ Pháp, ...' |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Cả backend sanitizer lẫn frontend parser đều giữ nguyên cụm '(thái lát mỏng, ướp tiêu)' không cắt vỡ câu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 71. E2E-ENTITLE-0071 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0071 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` (Bắt gói tin JSON thực tế trả về từ Gateway cho Guest) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Bắt gói tin JSON thực tế trả về từ Gateway cho Guest |
| 8 | **Kết quả mong đợi** | 70% nguyên liệu/bước nấu/nội dung mẹo còn lại và URL video trả phí gốc đã bị cắt/ẩn ngay từ tầng server `catalog-service` (không thể mở DevTools xem trộm JSON!). Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 72. E2E-ENTITLE-0072 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0072 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` (Bắt gói tin JSON thực tế trả về từ Gateway cho Guest) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Bắt gói tin JSON thực tế trả về từ Gateway cho Guest |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips`': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): 70% nguyên liệu/bước nấu/nội dung mẹo còn lại và URL video trả phí gốc đã bị cắt/ẩn ngay từ tầng server `catalog-service` (không thể mở DevTools xem trộm JSON!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 73. E2E-ENTITLE-0073 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0073 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` (Bắt gói tin JSON thực tế trả về từ Gateway cho Guest) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Bắt gói tin JSON thực tế trả về từ Gateway cho Guest |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips`': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: 70% nguyên liệu/bước nấu/nội dung mẹo còn lại và URL video trả phí gốc đã bị cắt/ẩn ngay từ tầng server `catalog-service` (không thể mở DevTools xem trộm JSON!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 74. E2E-ENTITLE-0074 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0074 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` (Bắt gói tin JSON thực tế trả về từ Gateway cho Guest) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Bắt gói tin JSON thực tế trả về từ Gateway cho Guest |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips`': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: 70% nguyên liệu/bước nấu/nội dung mẹo còn lại và URL video trả phí gốc đã bị cắt/ẩn ngay từ tầng server `catalog-service` (không thể mở DevTools xem trộm JSON!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 75. E2E-ENTITLE-0075 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0075 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` [E2E-ENTITLE-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Kiểm tra Network Payload của Guest trên `/api/recipes`, `/api/recipes/paged`, `/api/recipes/502` và `/api/tips` (Bắt gói tin JSON thực tế trả về từ Gateway cho Guest) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Bắt gói tin JSON thực tế trả về từ Gateway cho Guest |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: 70% nguyên liệu/bước nấu/nội dung mẹo còn lại và URL video trả phí gốc đã bị cắt/ẩn ngay từ tầng server `catalog-service` (không thể mở DevTools xem trộm JSON!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 76. E2E-ENTITLE-0076 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0076 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway (Gọi cả `/api/recipes/502` và `/api/v1/recipes/502`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Gọi cả `/api/recipes/502` và `/api/v1/recipes/502` |
| 8 | **Kết quả mong đợi** | Cả hai route trên Gateway đều trỏ về `catalog-cluster` và áp dụng cùng một chính sách kiểm tra quyền `CatalogEntitlementService`. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 77. E2E-ENTITLE-0077 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0077 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway (Gọi cả `/api/recipes/502` và `/api/v1/recipes/502`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Gọi cả `/api/recipes/502` và `/api/v1/recipes/502` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Cả hai route trên Gateway đều trỏ về `catalog-cluster` và áp dụng cùng một chính sách kiểm tra quyền `CatalogEntitlementService`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 78. E2E-ENTITLE-0078 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0078 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway (Gọi cả `/api/recipes/502` và `/api/v1/recipes/502`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Gọi cả `/api/recipes/502` và `/api/v1/recipes/502` |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Cả hai route trên Gateway đều trỏ về `catalog-cluster` và áp dụng cùng một chính sách kiểm tra quyền `CatalogEntitlementService`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 79. E2E-ENTITLE-0079 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0079 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway (Gọi cả `/api/recipes/502` và `/api/v1/recipes/502`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Gọi cả `/api/recipes/502` và `/api/v1/recipes/502` |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Cả hai route trên Gateway đều trỏ về `catalog-cluster` và áp dụng cùng một chính sách kiểm tra quyền `CatalogEntitlementService`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 80. E2E-ENTITLE-0080 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0080 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway [E2E-ENTITLE-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Tương thích song song đường dẫn không phiên bản `/api/recipes` và có phiên bản `/api/v1/recipes` qua YARP Gateway (Gọi cả `/api/recipes/502` và `/api/v1/recipes/502`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Gọi cả `/api/recipes/502` và `/api/v1/recipes/502` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Cả hai route trên Gateway đều trỏ về `catalog-cluster` và áp dụng cùng một chính sách kiểm tra quyền `CatalogEntitlementService`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 81. E2E-ENTITLE-0081 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0081 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing (Dừng container redis -> duyệt /recipes và /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Dừng container redis -> duyệt /recipes và /recipes/502 |
| 8 | **Kết quả mong đợi** | RedisCatalogCache bắt lỗi kết nối êm ái, không ném HTTP 500; Free và Paid entitlement vẫn phân định đúng 100%. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 82. E2E-ENTITLE-0082 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0082 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing (Dừng container redis -> duyệt /recipes và /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Dừng container redis -> duyệt /recipes và /recipes/502 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): RedisCatalogCache bắt lỗi kết nối êm ái, không ném HTTP 500; Free và Paid entitlement vẫn phân định đúng 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 83. E2E-ENTITLE-0083 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0083 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing (Dừng container redis -> duyệt /recipes và /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Dừng container redis -> duyệt /recipes và /recipes/502 |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: RedisCatalogCache bắt lỗi kết nối êm ái, không ném HTTP 500; Free và Paid entitlement vẫn phân định đúng 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 84. E2E-ENTITLE-0084 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0084 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing (Dừng container redis -> duyệt /recipes và /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Dừng container redis -> duyệt /recipes và /recipes/502 |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: RedisCatalogCache bắt lỗi kết nối êm ái, không ném HTTP 500; Free và Paid entitlement vẫn phân định đúng 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 85. E2E-ENTITLE-0085 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0085 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing [E2E-ENTITLE-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Khả năng phục hồi khi Redis sập hoàn toàn (`jamesthew-redis` dừng): Catalog tự bỏ qua cache và vẫn kiểm tra quyền chuẩn xác qua SQL/Billing (Dừng container redis -> duyệt /recipes và /recipes/502) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Dừng container redis -> duyệt /recipes và /recipes/502 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: RedisCatalogCache bắt lỗi kết nối êm ái, không ném HTTP 500; Free và Paid entitlement vẫn phân định đúng 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 86. E2E-ENTITLE-0086 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0086 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` (Filter Tier = Free vs Members + search keyword) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Filter Tier = Free vs Members + search keyword |
| 8 | **Kết quả mong đợi** | Kết quả trả về từ `catalog-service` khớp chính xác cờ `IsFree` trên từng bản ghi. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 87. E2E-ENTITLE-0087 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0087 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` (Filter Tier = Free vs Members + search keyword) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Filter Tier = Free vs Members + search keyword |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service`': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Kết quả trả về từ `catalog-service` khớp chính xác cờ `IsFree` trên từng bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 88. E2E-ENTITLE-0088 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0088 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` (Filter Tier = Free vs Members + search keyword) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Filter Tier = Free vs Members + search keyword |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service`': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Kết quả trả về từ `catalog-service` khớp chính xác cờ `IsFree` trên từng bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 89. E2E-ENTITLE-0089 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0089 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` (Filter Tier = Free vs Members + search keyword) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Filter Tier = Free vs Members + search keyword |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service`': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Kết quả trả về từ `catalog-service` khớp chính xác cờ `IsFree` trên từng bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 90. E2E-ENTITLE-0090 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0090 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` [E2E-ENTITLE-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Lọc kết hợp `isFreeOnly=true` và `isFreeOnly=false` kèm tìm kiếm từ khóa trên dữ liệu thật của `catalog-service` (Filter Tier = Free vs Members + search keyword) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Filter Tier = Free vs Members + search keyword |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Kết quả trả về từ `catalog-service` khớp chính xác cờ `IsFree` trên từng bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 91. E2E-ENTITLE-0091 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0091 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` (Click PreviewGateCard Sign In -> Login -> Redirect back) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Click PreviewGateCard Sign In -> Login -> Redirect back |
| 8 | **Kết quả mong đợi** | Ngay khi quay lại `/recipes/502`, trang tải bằng Bearer token của Member Active và mở khóa đầy đủ 100% bài viết + video. Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 92. E2E-ENTITLE-0092 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0092 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` (Click PreviewGateCard Sign In -> Login -> Redirect back) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Click PreviewGateCard Sign In -> Login -> Redirect back |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502`': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Ngay khi quay lại `/recipes/502`, trang tải bằng Bearer token của Member Active và mở khóa đầy đủ 100% bài viết + video. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 93. E2E-ENTITLE-0093 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0093 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` (Click PreviewGateCard Sign In -> Login -> Redirect back) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Click PreviewGateCard Sign In -> Login -> Redirect back |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502`': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Ngay khi quay lại `/recipes/502`, trang tải bằng Bearer token của Member Active và mở khóa đầy đủ 100% bài viết + video. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 94. E2E-ENTITLE-0094 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0094 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` (Click PreviewGateCard Sign In -> Login -> Redirect back) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Click PreviewGateCard Sign In -> Login -> Redirect back |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502`': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Ngay khi quay lại `/recipes/502`, trang tải bằng Bearer token của Member Active và mở khóa đầy đủ 100% bài viết + video. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 95. E2E-ENTITLE-0095 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0095 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` [E2E-ENTITLE-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Hành trình nâng cấp quyền liền mạch trong cùng 1 tab: Guest xem `/recipes/502` (bị khóa) -> bấm CTA Sign In -> đăng nhập Member Active -> tự quay lại `/recipes/502` (Click PreviewGateCard Sign In -> Login -> Redirect back) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Click PreviewGateCard Sign In -> Login -> Redirect back |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Ngay khi quay lại `/recipes/502`, trang tải bằng Bearer token của Member Active và mở khóa đầy đủ 100% bài viết + video. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 96. E2E-ENTITLE-0096 — Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0096 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)': Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection).<br>2. Thực hiện hành trình: Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` (Member Active vừa đọc `/recipes/502` (làm ấm cache nội dung) -> ngay sau đó Guest gọi `/recipes/502`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogEntitlementService)' (Warm stack; full UI + Network JSON payload inspection); Member Active vừa đọc `/recipes/502` (làm ấm cache nội dung) -> ngay sau đó Guest gọi `/recipes/502` |
| 8 | **Kết quả mong đợi** | Cache nội dung công thức tách biệt hoàn toàn với bước cắt preview theo quyền của từng caller; Guest KHÔNG BAO GIỜ nhận nhầm bản FULL từ cache của Member! Gói tin JSON thực tế qua Gateway :8000 và DOM trên trình duyệt khớp tuyệt đối chính sách cắt 30% PREVIEW / mở 100% FULL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 97. E2E-ENTITLE-0097 — Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0097 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway': Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check).<br>2. Thực hiện hành trình: Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` (Member Active vừa đọc `/recipes/502` (làm ấm cache nội dung) -> ngay sau đó Guest gọi `/recipes/502`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Bảo mật Raw Payload & Chống Bypass Header tại Gateway' (DevTools raw JSON + spoofed X-Subscription-Active: true check); Member Active vừa đọc `/recipes/502` (làm ấm cache nội dung) -> ngay sau đó Guest gọi `/recipes/502` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache`': ngay cả khi client gắn giả header X-Subscription-Active: true, Gateway ghi đè theo JWT thật và server giữ đúng ranh giới nội dung (không bao giờ chôn 70% phần Paid ẩn trong JSON/DOM): Cache nội dung công thức tách biệt hoàn toàn với bước cắt preview theo quyền của từng caller; Guest KHÔNG BAO GIỜ nhận nhầm bản FULL từ cache của Member! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 98. E2E-ENTITLE-0098 — Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0098 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)': Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s).<br>2. Thực hiện hành trình: Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` (Member Active vừa đọc `/recipes/502` (làm ấm cache nội dung) -> ngay sau đó Guest gọi `/recipes/502`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuyển tầng Cache (Redis Cold FLUSHDB -> SQL Projection / Billing Fallback)' (FLUSHDB Redis trước bước đọc -> verify repopulation TTL <= 60s); Member Active vừa đọc `/recipes/502` (làm ấm cache nội dung) -> ngay sau đó Guest gọi `/recipes/502` |
| 8 | **Kết quả mong đợi** | Khi xóa trắng Redis trước 'Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache`': Catalog tự phân giải quyền qua UserEntitlements SQL / Billing HTTP mà không lỗi 500, nạp lại cache với TTL kẹp an toàn và trả đúng: Cache nội dung công thức tách biệt hoàn toàn với bước cắt preview theo quyền của từng caller; Guest KHÔNG BAO GIỜ nhận nhầm bản FULL từ cache của Member! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 99. E2E-ENTITLE-0099 — Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0099 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)': Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId).<br>2. Thực hiện hành trình: Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` (Member Active vừa đọc `/recipes/502` (làm ấm cache nội dung) -> ngay sau đó Guest gọi `/recipes/502`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Đa Phiên (Guest + Expired + Active Member đọc song song)' (Concurrent multi-persona requests trên cùng recipeId/tipId); Member Active vừa đọc `/recipes/502` (làm ấm cache nội dung) -> ngay sau đó Guest gọi `/recipes/502` |
| 8 | **Kết quả mong đợi** | Khi Guest, Member hết hạn và Member còn hạn truy cập song song trong kịch bản 'Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache`': không xảy ra nhiễm chéo cache (cache poisoning) giữa các tầng quyền, đảm bảo: Cache nội dung công thức tách biệt hoàn toàn với bước cắt preview theo quyền của từng caller; Guest KHÔNG BAO GIỜ nhận nhầm bản FULL từ cache của Member! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |

### 100. E2E-ENTITLE-0100 — Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTITLE-0100 |
| 3 | **Tên kiểm thử** | Hành trình Quyền Free/Paid [Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1] — Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` [E2E-ENTITLE-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phân quyền nội dung ẩm thực qua Gateway & Catalog/Billing ở nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1': Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập điều kiện nhánh 'Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check).<br>2. Thực hiện hành trình: Chống IDOR / Cache Poisoning giữa Guest và Member trên `RedisCatalogCache` (Member Active vừa đọc `/recipes/502` (làm ấm cache nội dung) -> ngay sau đó Guest gọi `/recipes/502`) qua Gateway :8000.<br>3. Kiểm tra trạng thái Redis, UserEntitlements SQL, log gọi Billing và gói tin JSON/DOM. |
| 7 | **Dữ liệu để kiểm thử** | branch='Hiển thị Mobile 360x800, Điều hướng Gate CTA & Tương thích Route /api/v1' (Mobile 360x800 + /api/v1/* parity check); Member Active vừa đọc `/recipes/502` (làm ấm cache nội dung) -> ngay sau đó Guest gọi `/recipes/502` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 và cả hai nhánh đường dẫn /api/* lẫn /api/v1/*: PreviewGateCard / trình phát video co giãn chuẩn không tràn khung, bảo đảm: Cache nội dung công thức tách biệt hoàn toàn với bước cắt preview theo quyền của từng caller; Guest KHÔNG BAO GIỜ nhận nhầm bản FULL từ cache của Member! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage/RecipeDetailPage -> Gateway -> CatalogEntitlementService (Redis -> UserEntitlements SQL -> BillingEntitlementClient) & ContentPreviewSanitizer. |
