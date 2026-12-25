# E2E-IMPORT — Hành trình khởi động Stack 12 Container (`docker-compose`), Seed dữ liệu & Di trú Legacy Domain lũy đẳng (`sp_getapplock`)

- **Service / Tầng tích hợp:** `12-e2e` — Hành trình End-to-End xuyên suốt `Frontend SPA + YARP API Gateway + 8 Microservices + SQL/Redis/RabbitMQ`
- **Chuỗi thành phần tham gia:** `docker-compose.yml` Healthcheck DAG -> `backend` `DbInitializer` -> 6 bộ Legacy Importer (`Catalog`, `Contest`, `Community`, `Billing`, `Payment`, `Notification`) -> RabbitMQ Topology -> YARP Gateway -> React SPA
- **Mã nguồn đối chiếu:** `docker-compose.yml`, `backend/Data/DbInitializer.cs`, `services/catalog/Services/CatalogLegacyImporter.cs`, `services/*/Services/*LegacyImporter.cs`
- **Fixture & Topo kiểm thử:** Khởi động lạnh volume trống, nâng cấp từ `JamesThewDb` có sẵn với `SET IDENTITY_INSERT ON` + `sys.sp_getapplock`, bảo toàn sửa đổi mới qua `MigrationMarkers` khi restart, cô lập cổng nội bộ Docker.
- **Tổng số test case:** **100** (`Critical`: 70 · `Major`: 25 · `Minor`: 5)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường Compose tích hợp.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `E2E-IMPORT-0001` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0001] | Critical | Untested |
| 2 | `E2E-IMPORT-0002` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0002] | Critical | Untested |
| 3 | `E2E-IMPORT-0003` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0003] | Critical | Untested |
| 4 | `E2E-IMPORT-0004` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0004] | Critical | Untested |
| 5 | `E2E-IMPORT-0005` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0005] | Critical | Untested |
| 6 | `E2E-IMPORT-0006` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0006] | Critical | Untested |
| 7 | `E2E-IMPORT-0007` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0007] | Critical | Untested |
| 8 | `E2E-IMPORT-0008` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0008] | Critical | Untested |
| 9 | `E2E-IMPORT-0009` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0009] | Critical | Untested |
| 10 | `E2E-IMPORT-0010` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0010] | Critical | Untested |
| 11 | `E2E-IMPORT-0011` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0011] | Critical | Untested |
| 12 | `E2E-IMPORT-0012` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0012] | Critical | Untested |
| 13 | `E2E-IMPORT-0013` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0013] | Critical | Untested |
| 14 | `E2E-IMPORT-0014` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0014] | Critical | Untested |
| 15 | `E2E-IMPORT-0015` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0015] | Critical | Untested |
| 16 | `E2E-IMPORT-0016` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0016] | Critical | Untested |
| 17 | `E2E-IMPORT-0017` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0017] | Critical | Untested |
| 18 | `E2E-IMPORT-0018` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0018] | Critical | Untested |
| 19 | `E2E-IMPORT-0019` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0019] | Critical | Untested |
| 20 | `E2E-IMPORT-0020` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0020] | Critical | Untested |
| 21 | `E2E-IMPORT-0021` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0021] | Major | Untested |
| 22 | `E2E-IMPORT-0022` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0022] | Major | Untested |
| 23 | `E2E-IMPORT-0023` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0023] | Major | Untested |
| 24 | `E2E-IMPORT-0024` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0024] | Major | Untested |
| 25 | `E2E-IMPORT-0025` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0025] | Major | Untested |
| 26 | `E2E-IMPORT-0026` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0026] | Critical | Untested |
| 27 | `E2E-IMPORT-0027` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0027] | Critical | Untested |
| 28 | `E2E-IMPORT-0028` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0028] | Critical | Untested |
| 29 | `E2E-IMPORT-0029` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0029] | Critical | Untested |
| 30 | `E2E-IMPORT-0030` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0030] | Critical | Untested |
| 31 | `E2E-IMPORT-0031` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0031] | Critical | Untested |
| 32 | `E2E-IMPORT-0032` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0032] | Critical | Untested |
| 33 | `E2E-IMPORT-0033` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0033] | Critical | Untested |
| 34 | `E2E-IMPORT-0034` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0034] | Critical | Untested |
| 35 | `E2E-IMPORT-0035` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0035] | Critical | Untested |
| 36 | `E2E-IMPORT-0036` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0036] | Major | Untested |
| 37 | `E2E-IMPORT-0037` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0037] | Major | Untested |
| 38 | `E2E-IMPORT-0038` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0038] | Major | Untested |
| 39 | `E2E-IMPORT-0039` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0039] | Major | Untested |
| 40 | `E2E-IMPORT-0040` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0040] | Major | Untested |
| 41 | `E2E-IMPORT-0041` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0041] | Critical | Untested |
| 42 | `E2E-IMPORT-0042` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0042] | Critical | Untested |
| 43 | `E2E-IMPORT-0043` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0043] | Critical | Untested |
| 44 | `E2E-IMPORT-0044` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0044] | Critical | Untested |
| 45 | `E2E-IMPORT-0045` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0045] | Critical | Untested |
| 46 | `E2E-IMPORT-0046` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0046] | Critical | Untested |
| 47 | `E2E-IMPORT-0047` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0047] | Critical | Untested |
| 48 | `E2E-IMPORT-0048` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0048] | Critical | Untested |
| 49 | `E2E-IMPORT-0049` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0049] | Critical | Untested |
| 50 | `E2E-IMPORT-0050` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0050] | Critical | Untested |
| 51 | `E2E-IMPORT-0051` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0051] | Critical | Untested |
| 52 | `E2E-IMPORT-0052` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0052] | Critical | Untested |
| 53 | `E2E-IMPORT-0053` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0053] | Critical | Untested |
| 54 | `E2E-IMPORT-0054` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0054] | Critical | Untested |
| 55 | `E2E-IMPORT-0055` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0055] | Critical | Untested |
| 56 | `E2E-IMPORT-0056` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0056] | Critical | Untested |
| 57 | `E2E-IMPORT-0057` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0057] | Critical | Untested |
| 58 | `E2E-IMPORT-0058` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0058] | Critical | Untested |
| 59 | `E2E-IMPORT-0059` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0059] | Critical | Untested |
| 60 | `E2E-IMPORT-0060` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0060] | Critical | Untested |
| 61 | `E2E-IMPORT-0061` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0061] | Critical | Untested |
| 62 | `E2E-IMPORT-0062` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0062] | Critical | Untested |
| 63 | `E2E-IMPORT-0063` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0063] | Critical | Untested |
| 64 | `E2E-IMPORT-0064` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0064] | Critical | Untested |
| 65 | `E2E-IMPORT-0065` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0065] | Critical | Untested |
| 66 | `E2E-IMPORT-0066` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0066] | Major | Untested |
| 67 | `E2E-IMPORT-0067` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0067] | Major | Untested |
| 68 | `E2E-IMPORT-0068` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0068] | Major | Untested |
| 69 | `E2E-IMPORT-0069` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0069] | Major | Untested |
| 70 | `E2E-IMPORT-0070` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0070] | Major | Untested |
| 71 | `E2E-IMPORT-0071` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0071] | Minor | Untested |
| 72 | `E2E-IMPORT-0072` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0072] | Minor | Untested |
| 73 | `E2E-IMPORT-0073` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0073] | Minor | Untested |
| 74 | `E2E-IMPORT-0074` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0074] | Minor | Untested |
| 75 | `E2E-IMPORT-0075` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0075] | Minor | Untested |
| 76 | `E2E-IMPORT-0076` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0076] | Major | Untested |
| 77 | `E2E-IMPORT-0077` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0077] | Major | Untested |
| 78 | `E2E-IMPORT-0078` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0078] | Major | Untested |
| 79 | `E2E-IMPORT-0079` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0079] | Major | Untested |
| 80 | `E2E-IMPORT-0080` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0080] | Major | Untested |
| 81 | `E2E-IMPORT-0081` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0081] | Critical | Untested |
| 82 | `E2E-IMPORT-0082` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0082] | Critical | Untested |
| 83 | `E2E-IMPORT-0083` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0083] | Critical | Untested |
| 84 | `E2E-IMPORT-0084` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0084] | Critical | Untested |
| 85 | `E2E-IMPORT-0085` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0085] | Critical | Untested |
| 86 | `E2E-IMPORT-0086` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0086] | Critical | Untested |
| 87 | `E2E-IMPORT-0087` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0087] | Critical | Untested |
| 88 | `E2E-IMPORT-0088` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0088] | Critical | Untested |
| 89 | `E2E-IMPORT-0089` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0089] | Critical | Untested |
| 90 | `E2E-IMPORT-0090` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0090] | Critical | Untested |
| 91 | `E2E-IMPORT-0091` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0091] | Major | Untested |
| 92 | `E2E-IMPORT-0092` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0092] | Major | Untested |
| 93 | `E2E-IMPORT-0093` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0093] | Major | Untested |
| 94 | `E2E-IMPORT-0094` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0094] | Major | Untested |
| 95 | `E2E-IMPORT-0095` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0095] | Major | Untested |
| 96 | `E2E-IMPORT-0096` | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0096] | Critical | Untested |
| 97 | `E2E-IMPORT-0097` | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0097] | Critical | Untested |
| 98 | `E2E-IMPORT-0098` | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0098] | Critical | Untested |
| 99 | `E2E-IMPORT-0099` | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0099] | Critical | Untested |
| 100 | `E2E-IMPORT-0100` | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0100] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. E2E-IMPORT-0001 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0001 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` (Volume trống hoàn toàn (`docker compose down -v` -> `up -d`)).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Volume trống hoàn toàn (`docker compose down -v` -> `up -d`) |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: `sqlserver`, `redis`, `rabbitmq` lên `healthy` trước -> `backend` migrate & seed `JamesThewDb` -> 7 microservices migrate DB riêng & chạy Legacy Importer -> `gateway:8000/health` và `frontend:3000` sẵn sàng 100%. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 2. E2E-IMPORT-0002 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0002 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` (Volume trống hoàn toàn (`docker compose down -v` -> `up -d`)).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Volume trống hoàn toàn (`docker compose down -v` -> `up -d`) |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: `sqlserver`, `redis`, `rabbitmq` lên `healthy` trước -> `backend` migrate & seed `JamesThewDb` -> 7 microservices migrate DB riêng & chạy Legacy Importer -> `gateway:8000/health` và `frontend:3000` sẵn sàng 100%. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 3. E2E-IMPORT-0003 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0003 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` (Volume trống hoàn toàn (`docker compose down -v` -> `up -d`)).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Volume trống hoàn toàn (`docker compose down -v` -> `up -d`) |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy`': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: `sqlserver`, `redis`, `rabbitmq` lên `healthy` trước -> `backend` migrate & seed `JamesThewDb` -> 7 microservices migrate DB riêng & chạy Legacy Importer -> `gateway:8000/health` và `frontend:3000` sẵn sàng 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 4. E2E-IMPORT-0004 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0004 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` (Volume trống hoàn toàn (`docker compose down -v` -> `up -d`)).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Volume trống hoàn toàn (`docker compose down -v` -> `up -d`) |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy`': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: `sqlserver`, `redis`, `rabbitmq` lên `healthy` trước -> `backend` migrate & seed `JamesThewDb` -> 7 microservices migrate DB riêng & chạy Legacy Importer -> `gateway:8000/health` và `frontend:3000` sẵn sàng 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 5. E2E-IMPORT-0005 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0005 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` [E2E-IMPORT-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy` (Volume trống hoàn toàn (`docker compose down -v` -> `up -d`)).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Volume trống hoàn toàn (`docker compose down -v` -> `up -d`) |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Khởi động lạnh toàn bộ Stack 12 Container (`docker compose up`) theo đúng đồ thị phụ thuộc `service_healthy`': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: `sqlserver`, `redis`, `rabbitmq` lên `healthy` trước -> `backend` migrate & seed `JamesThewDb` -> 7 microservices migrate DB riêng & chạy Legacy Importer -> `gateway:8000/health` và `frontend:3000` sẵn sàng 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 6. E2E-IMPORT-0006 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0006 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) (GET `/health` trên từng container và qua Gateway).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); GET `/health` trên từng container và qua Gateway |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Tất cả 9 service trả HTTP `200 Healthy` sau giai đoạn khởi động. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 7. E2E-IMPORT-0007 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0007 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) (GET `/health` trên từng container và qua Gateway).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); GET `/health` trên từng container và qua Gateway |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Tất cả 9 service trả HTTP `200 Healthy` sau giai đoạn khởi động. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 8. E2E-IMPORT-0008 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0008 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) (GET `/health` trên từng container và qua Gateway).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); GET `/health` trên từng container và qua Gateway |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`)': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Tất cả 9 service trả HTTP `200 Healthy` sau giai đoạn khởi động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 9. E2E-IMPORT-0009 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0009 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) (GET `/health` trên từng container và qua Gateway).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); GET `/health` trên từng container và qua Gateway |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`)': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Tất cả 9 service trả HTTP `200 Healthy` sau giai đoạn khởi động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 10. E2E-IMPORT-0010 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0010 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) [E2E-IMPORT-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`) (GET `/health` trên từng container và qua Gateway).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); GET `/health` trên từng container và qua Gateway |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Kiểm tra toàn bộ 9 điểm cuối `/health` (Gateway `:8000`, Identity `:5000`, Billing `:5002`, Catalog `:5003`, Contest `:5004`, Payment `:5005`, Media `:5006`, Notification `:5007`, Community `:5008`)': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Tất cả 9 service trả HTTP `200 Healthy` sau giai đoạn khởi động. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 11. E2E-IMPORT-0011 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0011 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) (Kiểm tra bảng `Users` trong `JamesThewDb` và đăng nhập thử trên `/login`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Kiểm tra bảng `Users` trong `JamesThewDb` và đăng nhập thử trên `/login` |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Không hardcode mật khẩu yếu trong mã nguồn; tài khoản Admin và Chef đăng nhập thành công ngay từ giao diện `/login`. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 12. E2E-IMPORT-0012 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0012 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) (Kiểm tra bảng `Users` trong `JamesThewDb` và đăng nhập thử trên `/login`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Kiểm tra bảng `Users` trong `JamesThewDb` và đăng nhập thử trên `/login` |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Không hardcode mật khẩu yếu trong mã nguồn; tài khoản Admin và Chef đăng nhập thành công ngay từ giao diện `/login`. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 13. E2E-IMPORT-0013 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0013 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) (Kiểm tra bảng `Users` trong `JamesThewDb` và đăng nhập thử trên `/login`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Kiểm tra bảng `Users` trong `JamesThewDb` và đăng nhập thử trên `/login` |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản '`DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`)': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Không hardcode mật khẩu yếu trong mã nguồn; tài khoản Admin và Chef đăng nhập thành công ngay từ giao diện `/login`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 14. E2E-IMPORT-0014 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0014 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) (Kiểm tra bảng `Users` trong `JamesThewDb` và đăng nhập thử trên `/login`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Kiểm tra bảng `Users` trong `JamesThewDb` và đăng nhập thử trên `/login` |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở '`DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`)': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Không hardcode mật khẩu yếu trong mã nguồn; tài khoản Admin và Chef đăng nhập thành công ngay từ giao diện `/login`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 15. E2E-IMPORT-0015 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0015 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) [E2E-IMPORT-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: `DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`) (Kiểm tra bảng `Users` trong `JamesThewDb` và đăng nhập thử trên `/login`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Kiểm tra bảng `Users` trong `JamesThewDb` và đăng nhập thử trên `/login` |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho '`DbInitializer` trên `backend` khởi tạo tài khoản mẫu (Admin, Resident Chef, Demo Member) với mật khẩu băm BCrypt từ biến môi trường (`ADMIN_SEED_PASSWORD`)': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Không hardcode mật khẩu yếu trong mã nguồn; tài khoản Admin và Chef đăng nhập thành công ngay từ giao diện `/login`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 16. E2E-IMPORT-0016 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0016 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) (Đối chiếu `JamesThewDb` vs `JamesThewCatalogDb` và mở `/recipes`, `/tips`, `/faqs`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Đối chiếu `JamesThewDb` vs `JamesThewCatalogDb` và mở `/recipes`, `/tips`, `/faqs` |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: 100% `CategoryId`, `RecipeId`, `TipId`, `FaqId` khớp y hệt bản gốc; `AuthorName` được nối từ bảng `Users`; `FeedbackCount` ban đầu được tổng hợp chính xác; đánh dấu `legacy-catalog-v1` vào `CatalogMigrationMarkers`. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 17. E2E-IMPORT-0017 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0017 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) (Đối chiếu `JamesThewDb` vs `JamesThewCatalogDb` và mở `/recipes`, `/tips`, `/faqs`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Đối chiếu `JamesThewDb` vs `JamesThewCatalogDb` và mở `/recipes`, `/tips`, `/faqs` |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: 100% `CategoryId`, `RecipeId`, `TipId`, `FaqId` khớp y hệt bản gốc; `AuthorName` được nối từ bảng `Users`; `FeedbackCount` ban đầu được tổng hợp chính xác; đánh dấu `legacy-catalog-v1` vào `CatalogMigrationMarkers`. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 18. E2E-IMPORT-0018 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0018 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) (Đối chiếu `JamesThewDb` vs `JamesThewCatalogDb` và mở `/recipes`, `/tips`, `/faqs`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Đối chiếu `JamesThewDb` vs `JamesThewCatalogDb` và mở `/recipes`, `/tips`, `/faqs` |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản '`CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`)': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: 100% `CategoryId`, `RecipeId`, `TipId`, `FaqId` khớp y hệt bản gốc; `AuthorName` được nối từ bảng `Users`; `FeedbackCount` ban đầu được tổng hợp chính xác; đánh dấu `legacy-catalog-v1` vào `CatalogMigrationMarkers`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 19. E2E-IMPORT-0019 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0019 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) (Đối chiếu `JamesThewDb` vs `JamesThewCatalogDb` và mở `/recipes`, `/tips`, `/faqs`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Đối chiếu `JamesThewDb` vs `JamesThewCatalogDb` và mở `/recipes`, `/tips`, `/faqs` |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở '`CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`)': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: 100% `CategoryId`, `RecipeId`, `TipId`, `FaqId` khớp y hệt bản gốc; `AuthorName` được nối từ bảng `Users`; `FeedbackCount` ban đầu được tổng hợp chính xác; đánh dấu `legacy-catalog-v1` vào `CatalogMigrationMarkers`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 20. E2E-IMPORT-0020 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0020 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) [E2E-IMPORT-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: `CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`) (Đối chiếu `JamesThewDb` vs `JamesThewCatalogDb` và mở `/recipes`, `/tips`, `/faqs`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Đối chiếu `JamesThewDb` vs `JamesThewCatalogDb` và mở `/recipes`, `/tips`, `/faqs` |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho '`CatalogLegacyImporter` di trú đầy đủ `Categories`, `Recipes`, `Tips` và `Faqs` sang `JamesThewCatalogDb` giữ nguyên khóa chính (`SET IDENTITY_INSERT ON`)': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: 100% `CategoryId`, `RecipeId`, `TipId`, `FaqId` khớp y hệt bản gốc; `AuthorName` được nối từ bảng `Users`; `FeedbackCount` ban đầu được tổng hợp chính xác; đánh dấu `legacy-catalog-v1` vào `CatalogMigrationMarkers`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 21. E2E-IMPORT-0021 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0021 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) (Bản ghi catalog cũ có `VideoUrl = NULL` trong khi legacy có link video mới).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Bản ghi catalog cũ có `VideoUrl = NULL` trong khi legacy có link video mới |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Câu lệnh `UPDATE ... INNER JOIN` bổ sung đúng `VideoUrl` và xóa cache Redis khi `updatedRecipes > 0`. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 22. E2E-IMPORT-0022 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0022 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) (Bản ghi catalog cũ có `VideoUrl = NULL` trong khi legacy có link video mới).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Bản ghi catalog cũ có `VideoUrl = NULL` trong khi legacy có link video mới |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Câu lệnh `UPDATE ... INNER JOIN` bổ sung đúng `VideoUrl` và xóa cache Redis khi `updatedRecipes > 0`. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 23. E2E-IMPORT-0023 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0023 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) (Bản ghi catalog cũ có `VideoUrl = NULL` trong khi legacy có link video mới).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Bản ghi catalog cũ có `VideoUrl = NULL` trong khi legacy có link video mới |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản '`CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`)': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Câu lệnh `UPDATE ... INNER JOIN` bổ sung đúng `VideoUrl` và xóa cache Redis khi `updatedRecipes > 0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 24. E2E-IMPORT-0024 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0024 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) (Bản ghi catalog cũ có `VideoUrl = NULL` trong khi legacy có link video mới).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Bản ghi catalog cũ có `VideoUrl = NULL` trong khi legacy có link video mới |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở '`CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`)': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Câu lệnh `UPDATE ... INNER JOIN` bổ sung đúng `VideoUrl` và xóa cache Redis khi `updatedRecipes > 0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 25. E2E-IMPORT-0025 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0025 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) [E2E-IMPORT-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: `CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`) (Bản ghi catalog cũ có `VideoUrl = NULL` trong khi legacy có link video mới).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Bản ghi catalog cũ có `VideoUrl = NULL` trong khi legacy có link video mới |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho '`CatalogLegacyImporter.BuildMissingVideoSyncSql` tự đồng bộ bổ sung `VideoUrl` còn thiếu và tự động xóa Redis cache (`cache.InvalidateAsync`)': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Câu lệnh `UPDATE ... INNER JOIN` bổ sung đúng `VideoUrl` và xóa cache Redis khi `updatedRecipes > 0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 26. E2E-IMPORT-0026 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0026 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc (2 tiến trình `CatalogLegacyImporter.ImportAsync` chạy song song trên cùng SQL Server).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); 2 tiến trình `CatalogLegacyImporter.ImportAsync` chạy song song trên cùng SQL Server |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Replica 1 giữ khóa Exclusive và import + ghi `MigrationMarker`; Replica 2 chờ khóa xong thấy đã có marker nên thoát êm, KHÔNG bị lỗi trùng khóa chính `PRIMARY KEY`! Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 27. E2E-IMPORT-0027 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0027 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc (2 tiến trình `CatalogLegacyImporter.ImportAsync` chạy song song trên cùng SQL Server).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); 2 tiến trình `CatalogLegacyImporter.ImportAsync` chạy song song trên cùng SQL Server |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Replica 1 giữ khóa Exclusive và import + ghi `MigrationMarker`; Replica 2 chờ khóa xong thấy đã có marker nên thoát êm, KHÔNG bị lỗi trùng khóa chính `PRIMARY KEY`! 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 28. E2E-IMPORT-0028 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0028 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc (2 tiến trình `CatalogLegacyImporter.ImportAsync` chạy song song trên cùng SQL Server).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); 2 tiến trình `CatalogLegacyImporter.ImportAsync` chạy song song trên cùng SQL Server |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Replica 1 giữ khóa Exclusive và import + ghi `MigrationMarker`; Replica 2 chờ khóa xong thấy đã có marker nên thoát êm, KHÔNG bị lỗi trùng khóa chính `PRIMARY KEY`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 29. E2E-IMPORT-0029 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0029 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc (2 tiến trình `CatalogLegacyImporter.ImportAsync` chạy song song trên cùng SQL Server).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); 2 tiến trình `CatalogLegacyImporter.ImportAsync` chạy song song trên cùng SQL Server |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Replica 1 giữ khóa Exclusive và import + ghi `MigrationMarker`; Replica 2 chờ khóa xong thấy đã có marker nên thoát êm, KHÔNG bị lỗi trùng khóa chính `PRIMARY KEY`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 30. E2E-IMPORT-0030 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0030 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc [E2E-IMPORT-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc (2 tiến trình `CatalogLegacyImporter.ImportAsync` chạy song song trên cùng SQL Server).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); 2 tiến trình `CatalogLegacyImporter.ImportAsync` chạy song song trên cùng SQL Server |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Khóa phân tán SQL `sys.sp_getapplock` (`'JamesThew.CatalogService.LegacyImport'`) chống xung đột khi khởi động 2 replica `catalog-service` cùng lúc': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Replica 1 giữ khóa Exclusive và import + ghi `MigrationMarker`; Replica 2 chờ khóa xong thấy đã có marker nên thoát êm, KHÔNG bị lỗi trùng khóa chính `PRIMARY KEY`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 31. E2E-IMPORT-0031 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0031 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc (Mở `/contests`, `/contests/{id}` và `/announcements` sau khởi động).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Mở `/contests`, `/contests/{id}` và `/announcements` sau khởi động |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Danh sách cuộc thi, số phiếu bình chọn và bảng vàng Hall of Fame hiển thị đầy đủ dữ liệu lịch sử. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 32. E2E-IMPORT-0032 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0032 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc (Mở `/contests`, `/contests/{id}` và `/announcements` sau khởi động).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Mở `/contests`, `/contests/{id}` và `/announcements` sau khởi động |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Danh sách cuộc thi, số phiếu bình chọn và bảng vàng Hall of Fame hiển thị đầy đủ dữ liệu lịch sử. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 33. E2E-IMPORT-0033 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0033 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc (Mở `/contests`, `/contests/{id}` và `/announcements` sau khởi động).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Mở `/contests`, `/contests/{id}` và `/announcements` sau khởi động |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản '`ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Danh sách cuộc thi, số phiếu bình chọn và bảng vàng Hall of Fame hiển thị đầy đủ dữ liệu lịch sử. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 34. E2E-IMPORT-0034 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0034 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc (Mở `/contests`, `/contests/{id}` và `/announcements` sau khởi động).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Mở `/contests`, `/contests/{id}` và `/announcements` sau khởi động |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở '`ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Danh sách cuộc thi, số phiếu bình chọn và bảng vàng Hall of Fame hiển thị đầy đủ dữ liệu lịch sử. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 35. E2E-IMPORT-0035 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0035 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc [E2E-IMPORT-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: `ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc (Mở `/contests`, `/contests/{id}` và `/announcements` sau khởi động).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Mở `/contests`, `/contests/{id}` và `/announcements` sau khởi động |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho '`ContestLegacyImporter` di trú `Contests`, `ContestEntries`, `ContestVotes` và `Announcements` sang `JamesThewContestDb` bảo toàn quan hệ khóa ngoại và người thắng cuộc': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Danh sách cuộc thi, số phiếu bình chọn và bảng vàng Hall of Fame hiển thị đầy đủ dữ liệu lịch sử. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 36. E2E-IMPORT-0036 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0036 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` (Mở `/recipes/{id}` (khu vực đánh giá) và `/admin?tab=feedback`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Mở `/recipes/{id}` (khu vực đánh giá) và `/admin?tab=feedback` |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Bình luận lịch sử hiển thị đúng dưới từng công thức và xuất hiện đầy đủ trong bảng kiểm duyệt Admin. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 37. E2E-IMPORT-0037 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0037 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` (Mở `/recipes/{id}` (khu vực đánh giá) và `/admin?tab=feedback`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Mở `/recipes/{id}` (khu vực đánh giá) và `/admin?tab=feedback` |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Bình luận lịch sử hiển thị đúng dưới từng công thức và xuất hiện đầy đủ trong bảng kiểm duyệt Admin. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 38. E2E-IMPORT-0038 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0038 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` (Mở `/recipes/{id}` (khu vực đánh giá) và `/admin?tab=feedback`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Mở `/recipes/{id}` (khu vực đánh giá) và `/admin?tab=feedback` |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản '`CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb`': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Bình luận lịch sử hiển thị đúng dưới từng công thức và xuất hiện đầy đủ trong bảng kiểm duyệt Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 39. E2E-IMPORT-0039 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0039 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` (Mở `/recipes/{id}` (khu vực đánh giá) và `/admin?tab=feedback`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Mở `/recipes/{id}` (khu vực đánh giá) và `/admin?tab=feedback` |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở '`CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb`': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Bình luận lịch sử hiển thị đúng dưới từng công thức và xuất hiện đầy đủ trong bảng kiểm duyệt Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 40. E2E-IMPORT-0040 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0040 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` [E2E-IMPORT-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: `CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb` (Mở `/recipes/{id}` (khu vực đánh giá) và `/admin?tab=feedback`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Mở `/recipes/{id}` (khu vực đánh giá) và `/admin?tab=feedback` |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho '`CommunityLegacyImporter` di trú `Feedbacks` (cả feedback công thức lẫn góp ý website) sang `JamesThewCommunityDb`': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Bình luận lịch sử hiển thị đúng dưới từng công thức và xuất hiện đầy đủ trong bảng kiểm duyệt Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 41. E2E-IMPORT-0041 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0041 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 (Đăng nhập Demo Member mở `/profile` & Admin mở `/admin?tab=overview`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Đăng nhập Demo Member mở `/profile` & Admin mở `/admin?tab=overview` |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Hạn gói của thành viên hiện có hoạt động đúng trên `billing-service` (đọc được bài Paid ngay!); doanh thu lịch sử khớp trên `payment-service` và Admin Revenue. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 42. E2E-IMPORT-0042 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0042 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 (Đăng nhập Demo Member mở `/profile` & Admin mở `/admin?tab=overview`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Đăng nhập Demo Member mở `/profile` & Admin mở `/admin?tab=overview` |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Hạn gói của thành viên hiện có hoạt động đúng trên `billing-service` (đọc được bài Paid ngay!); doanh thu lịch sử khớp trên `payment-service` và Admin Revenue. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 43. E2E-IMPORT-0043 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0043 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 (Đăng nhập Demo Member mở `/profile` & Admin mở `/admin?tab=overview`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Đăng nhập Demo Member mở `/profile` & Admin mở `/admin?tab=overview` |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Hạn gói của thành viên hiện có hoạt động đúng trên `billing-service` (đọc được bài Paid ngay!); doanh thu lịch sử khớp trên `payment-service` và Admin Revenue. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 44. E2E-IMPORT-0044 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0044 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 (Đăng nhập Demo Member mở `/profile` & Admin mở `/admin?tab=overview`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Đăng nhập Demo Member mở `/profile` & Admin mở `/admin?tab=overview` |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Hạn gói của thành viên hiện có hoạt động đúng trên `billing-service` (đọc được bài Paid ngay!); doanh thu lịch sử khớp trên `payment-service` và Admin Revenue. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 45. E2E-IMPORT-0045 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0045 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 [E2E-IMPORT-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90 (Đăng nhập Demo Member mở `/profile` & Admin mở `/admin?tab=overview`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Đăng nhập Demo Member mở `/profile` & Admin mở `/admin?tab=overview` |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Di trú dữ liệu `Billing` và `Payment` (`PaymentMigrationMarker` / `BillingLegacyImporter`): bảo toàn lịch sử thu phí, hạn gói hội viên và tỷ lệ chia doanh thu 10/90': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Hạn gói của thành viên hiện có hoạt động đúng trên `billing-service` (đọc được bài Paid ngay!); doanh thu lịch sử khớp trên `payment-service` và Admin Revenue. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 46. E2E-IMPORT-0046 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0046 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` (Đăng nhập Member cũ ngay sau khi nâng cấp lên kiến trúc microservice -> Admin tạo Contest mới).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Đăng nhập Member cũ ngay sau khi nâng cấp lên kiến trúc microservice -> Admin tạo Contest mới |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Nhờ `Recipients` đã được import sẵn, các Member Active hiện hữu nhận ngay thông báo tự động mà không cần phải mua gói lại! Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 47. E2E-IMPORT-0047 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0047 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` (Đăng nhập Member cũ ngay sau khi nâng cấp lên kiến trúc microservice -> Admin tạo Contest mới).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Đăng nhập Member cũ ngay sau khi nâng cấp lên kiến trúc microservice -> Admin tạo Contest mới |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Nhờ `Recipients` đã được import sẵn, các Member Active hiện hữu nhận ngay thông báo tự động mà không cần phải mua gói lại! 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 48. E2E-IMPORT-0048 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0048 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` (Đăng nhập Member cũ ngay sau khi nâng cấp lên kiến trúc microservice -> Admin tạo Contest mới).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Đăng nhập Member cũ ngay sau khi nâng cấp lên kiến trúc microservice -> Admin tạo Contest mới |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản '`LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb`': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Nhờ `Recipients` đã được import sẵn, các Member Active hiện hữu nhận ngay thông báo tự động mà không cần phải mua gói lại! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 49. E2E-IMPORT-0049 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0049 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` (Đăng nhập Member cũ ngay sau khi nâng cấp lên kiến trúc microservice -> Admin tạo Contest mới).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Đăng nhập Member cũ ngay sau khi nâng cấp lên kiến trúc microservice -> Admin tạo Contest mới |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở '`LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb`': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Nhờ `Recipients` đã được import sẵn, các Member Active hiện hữu nhận ngay thông báo tự động mà không cần phải mua gói lại! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 50. E2E-IMPORT-0050 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0050 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` [E2E-IMPORT-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: `LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb` (Đăng nhập Member cũ ngay sau khi nâng cấp lên kiến trúc microservice -> Admin tạo Contest mới).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Đăng nhập Member cũ ngay sau khi nâng cấp lên kiến trúc microservice -> Admin tạo Contest mới |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho '`LegacyNotificationImporter` đồng bộ danh sách `Recipients` (email, role, hạn gói VIP) và hộp thư `Notifications` sang `JamesThewNotificationDb`': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Nhờ `Recipients` đã được import sẵn, các Member Active hiện hữu nhận ngay thông báo tự động mà không cần phải mua gói lại! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 51. E2E-IMPORT-0051 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0051 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! (1) Khởi động lần 1 -> 2) Sửa tiêu đề Recipe 501 trên Catalog -> 3) Restart toàn bộ microservices).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); 1) Khởi động lần 1 -> 2) Sửa tiêu đề Recipe 501 trên Catalog -> 3) Restart toàn bộ microservices |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Các bảng `MigrationMarkers` chặn chạy lại import; tổng số dòng giữ nguyên 100% và tiêu đề mới của Recipe 501 trên `JamesThewCatalogDb` không bị ghi đè ngược bởi dữ liệu cũ trong `JamesThewDb`! Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 52. E2E-IMPORT-0052 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0052 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! (1) Khởi động lần 1 -> 2) Sửa tiêu đề Recipe 501 trên Catalog -> 3) Restart toàn bộ microservices).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); 1) Khởi động lần 1 -> 2) Sửa tiêu đề Recipe 501 trên Catalog -> 3) Restart toàn bộ microservices |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Các bảng `MigrationMarkers` chặn chạy lại import; tổng số dòng giữ nguyên 100% và tiêu đề mới của Recipe 501 trên `JamesThewCatalogDb` không bị ghi đè ngược bởi dữ liệu cũ trong `JamesThewDb`! 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 53. E2E-IMPORT-0053 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0053 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! (1) Khởi động lần 1 -> 2) Sửa tiêu đề Recipe 501 trên Catalog -> 3) Restart toàn bộ microservices).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); 1) Khởi động lần 1 -> 2) Sửa tiêu đề Recipe 501 trên Catalog -> 3) Restart toàn bộ microservices |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng!': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Các bảng `MigrationMarkers` chặn chạy lại import; tổng số dòng giữ nguyên 100% và tiêu đề mới của Recipe 501 trên `JamesThewCatalogDb` không bị ghi đè ngược bởi dữ liệu cũ trong `JamesThewDb`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 54. E2E-IMPORT-0054 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0054 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! (1) Khởi động lần 1 -> 2) Sửa tiêu đề Recipe 501 trên Catalog -> 3) Restart toàn bộ microservices).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); 1) Khởi động lần 1 -> 2) Sửa tiêu đề Recipe 501 trên Catalog -> 3) Restart toàn bộ microservices |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng!': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Các bảng `MigrationMarkers` chặn chạy lại import; tổng số dòng giữ nguyên 100% và tiêu đề mới của Recipe 501 trên `JamesThewCatalogDb` không bị ghi đè ngược bởi dữ liệu cũ trong `JamesThewDb`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 55. E2E-IMPORT-0055 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0055 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! [E2E-IMPORT-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng! (1) Khởi động lần 1 -> 2) Sửa tiêu đề Recipe 501 trên Catalog -> 3) Restart toàn bộ microservices).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); 1) Khởi động lần 1 -> 2) Sửa tiêu đề Recipe 501 trên Catalog -> 3) Restart toàn bộ microservices |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Tính lũy đẳng tuyệt đối khi Khởi động lại toàn bộ Stack (`docker compose restart`): KHÔNG nhân đôi bất kỳ bản ghi nào và KHÔNG ghi đè sửa đổi mới của người dùng!': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Các bảng `MigrationMarkers` chặn chạy lại import; tổng số dòng giữ nguyên 100% và tiêu đề mới của Recipe 501 trên `JamesThewCatalogDb` không bị ghi đè ngược bởi dữ liệu cũ trong `JamesThewDb`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 56. E2E-IMPORT-0056 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0056 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động (Kiểm tra RabbitMQ Management API sau khi stack lên healthy).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Kiểm tra RabbitMQ Management API sau khi stack lên healthy |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Toàn bộ exchange `jamesthew.events` (durable topic) và các queue `jamesthew.notification.queue`, `jamesthew.catalog.sync.queue`, `jamesthew.subscription.queue`, `jamesthew.contest.queue` cùng DLX/DLQ được khai báo và bind đầy đủ. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 57. E2E-IMPORT-0057 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0057 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động (Kiểm tra RabbitMQ Management API sau khi stack lên healthy).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Kiểm tra RabbitMQ Management API sau khi stack lên healthy |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Toàn bộ exchange `jamesthew.events` (durable topic) và các queue `jamesthew.notification.queue`, `jamesthew.catalog.sync.queue`, `jamesthew.subscription.queue`, `jamesthew.contest.queue` cùng DLX/DLQ được khai báo và bind đầy đủ. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 58. E2E-IMPORT-0058 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0058 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động (Kiểm tra RabbitMQ Management API sau khi stack lên healthy).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Kiểm tra RabbitMQ Management API sau khi stack lên healthy |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Toàn bộ exchange `jamesthew.events` (durable topic) và các queue `jamesthew.notification.queue`, `jamesthew.catalog.sync.queue`, `jamesthew.subscription.queue`, `jamesthew.contest.queue` cùng DLX/DLQ được khai báo và bind đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 59. E2E-IMPORT-0059 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0059 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động (Kiểm tra RabbitMQ Management API sau khi stack lên healthy).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Kiểm tra RabbitMQ Management API sau khi stack lên healthy |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Toàn bộ exchange `jamesthew.events` (durable topic) và các queue `jamesthew.notification.queue`, `jamesthew.catalog.sync.queue`, `jamesthew.subscription.queue`, `jamesthew.contest.queue` cùng DLX/DLQ được khai báo và bind đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 60. E2E-IMPORT-0060 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0060 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động [E2E-IMPORT-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động (Kiểm tra RabbitMQ Management API sau khi stack lên healthy).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Kiểm tra RabbitMQ Management API sau khi stack lên healthy |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Tự động khởi tạo Topology RabbitMQ (`jamesthew.events`, các Queue chính và Dead-Letter Exchanges/Queues `.dead`) khi các consumer khởi động': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Toàn bộ exchange `jamesthew.events` (durable topic) và các queue `jamesthew.notification.queue`, `jamesthew.catalog.sync.queue`, `jamesthew.subscription.queue`, `jamesthew.contest.queue` cùng DLX/DLQ được khai báo và bind đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 61. E2E-IMPORT-0061 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0061 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes (Khởi chạy container với `JWT_KEY='too_short_key'`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Khởi chạy container với `JWT_KEY='too_short_key'` |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Service dừng ngay lúc startup với `InvalidOperationException` rõ ràng thay vì chạy với khóa yếu mất an toàn. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 62. E2E-IMPORT-0062 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0062 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes (Khởi chạy container với `JWT_KEY='too_short_key'`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Khởi chạy container với `JWT_KEY='too_short_key'` |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Service dừng ngay lúc startup với `InvalidOperationException` rõ ràng thay vì chạy với khóa yếu mất an toàn. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 63. E2E-IMPORT-0063 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0063 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes (Khởi chạy container với `JWT_KEY='too_short_key'`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Khởi chạy container với `JWT_KEY='too_short_key'` |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Service dừng ngay lúc startup với `InvalidOperationException` rõ ràng thay vì chạy với khóa yếu mất an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 64. E2E-IMPORT-0064 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0064 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes (Khởi chạy container với `JWT_KEY='too_short_key'`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Khởi chạy container với `JWT_KEY='too_short_key'` |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Service dừng ngay lúc startup với `InvalidOperationException` rõ ràng thay vì chạy với khóa yếu mất an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 65. E2E-IMPORT-0065 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0065 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes [E2E-IMPORT-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes (Khởi chạy container với `JWT_KEY='too_short_key'`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Khởi chạy container với `JWT_KEY='too_short_key'` |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Chặn khởi động Fail-Fast (`JwtKeyValidator`) nếu biến môi trường `JWT_KEY` thiếu hoặc ngắn hơn 32 UTF-8 bytes': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Service dừng ngay lúc startup với `InvalidOperationException` rõ ràng thay vì chạy với khóa yếu mất an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 66. E2E-IMPORT-0066 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0066 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) (Gateway khởi động với `Cors__AllowedOrigins` rỗng).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Gateway khởi động với `Cors__AllowedOrigins` rỗng |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: `gateway/Program.cs` ném `InvalidOperationException("Cors:AllowedOrigins must contain at least one frontend origin.")`. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 67. E2E-IMPORT-0067 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0067 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) (Gateway khởi động với `Cors__AllowedOrigins` rỗng).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Gateway khởi động với `Cors__AllowedOrigins` rỗng |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: `gateway/Program.cs` ném `InvalidOperationException("Cors:AllowedOrigins must contain at least one frontend origin.")`. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 68. E2E-IMPORT-0068 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0068 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) (Gateway khởi động với `Cors__AllowedOrigins` rỗng).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Gateway khởi động với `Cors__AllowedOrigins` rỗng |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống)': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: `gateway/Program.cs` ném `InvalidOperationException("Cors:AllowedOrigins must contain at least one frontend origin.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 69. E2E-IMPORT-0069 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0069 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) (Gateway khởi động với `Cors__AllowedOrigins` rỗng).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Gateway khởi động với `Cors__AllowedOrigins` rỗng |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống)': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: `gateway/Program.cs` ném `InvalidOperationException("Cors:AllowedOrigins must contain at least one frontend origin.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 70. E2E-IMPORT-0070 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0070 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) [E2E-IMPORT-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống) (Gateway khởi động với `Cors__AllowedOrigins` rỗng).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Gateway khởi động với `Cors__AllowedOrigins` rỗng |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Chặn khởi động Fail-Fast trên Gateway nếu thiếu `Cors:AllowedOrigins` (`FRONTEND_ORIGIN` trống)': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: `gateway/Program.cs` ném `InvalidOperationException("Cors:AllowedOrigins must contain at least one frontend origin.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 71. E2E-IMPORT-0071 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0071 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình (Truyền `LegacyConnection` trỏ khác `DataSource` hoặc `null`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Truyền `LegacyConnection` trỏ khác `DataSource` hoặc `null` |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Ném `InvalidOperationException` tường minh giải thích yêu cầu cùng SQL Server instance để cross-database join. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 72. E2E-IMPORT-0072 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0072 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình (Truyền `LegacyConnection` trỏ khác `DataSource` hoặc `null`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Truyền `LegacyConnection` trỏ khác `DataSource` hoặc `null` |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Ném `InvalidOperationException` tường minh giải thích yêu cầu cùng SQL Server instance để cross-database join. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 73. E2E-IMPORT-0073 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0073 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình (Truyền `LegacyConnection` trỏ khác `DataSource` hoặc `null`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Truyền `LegacyConnection` trỏ khác `DataSource` hoặc `null` |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Ném `InvalidOperationException` tường minh giải thích yêu cầu cùng SQL Server instance để cross-database join. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 74. E2E-IMPORT-0074 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0074 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình (Truyền `LegacyConnection` trỏ khác `DataSource` hoặc `null`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Truyền `LegacyConnection` trỏ khác `DataSource` hoặc `null` |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Ném `InvalidOperationException` tường minh giải thích yêu cầu cùng SQL Server instance để cross-database join. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 75. E2E-IMPORT-0075 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0075 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình [E2E-IMPORT-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình (Truyền `LegacyConnection` trỏ khác `DataSource` hoặc `null`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Truyền `LegacyConnection` trỏ khác `DataSource` hoặc `null` |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Kiểm tra an toàn cấu hình `CatalogLegacyImporter` khi `LegacyConnection` khác SQL Server instance hoặc thiếu cấu hình': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Ném `InvalidOperationException` tường minh giải thích yêu cầu cùng SQL Server instance để cross-database join. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 76. E2E-IMPORT-0076 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0076 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây (Trì hoãn container `rabbitmq` 10s khi boot).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Trì hoãn container `rabbitmq` 10s khi boot |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Các worker (`RabbitMqTopicConsumerBase` / `RabbitMqConsumerWorker`) log warning và tự retry kết nối thành công mà không làm crash container HTTP API. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 77. E2E-IMPORT-0077 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0077 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây (Trì hoãn container `rabbitmq` 10s khi boot).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Trì hoãn container `rabbitmq` 10s khi boot |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Các worker (`RabbitMqTopicConsumerBase` / `RabbitMqConsumerWorker`) log warning và tự retry kết nối thành công mà không làm crash container HTTP API. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 78. E2E-IMPORT-0078 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0078 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây (Trì hoãn container `rabbitmq` 10s khi boot).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Trì hoãn container `rabbitmq` 10s khi boot |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Các worker (`RabbitMqTopicConsumerBase` / `RabbitMqConsumerWorker`) log warning và tự retry kết nối thành công mà không làm crash container HTTP API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 79. E2E-IMPORT-0079 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0079 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây (Trì hoãn container `rabbitmq` 10s khi boot).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Trì hoãn container `rabbitmq` 10s khi boot |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Các worker (`RabbitMqTopicConsumerBase` / `RabbitMqConsumerWorker`) log warning và tự retry kết nối thành công mà không làm crash container HTTP API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 80. E2E-IMPORT-0080 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0080 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây [E2E-IMPORT-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây (Trì hoãn container `rabbitmq` 10s khi boot).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Trì hoãn container `rabbitmq` 10s khi boot |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Khả năng tự phục hồi vòng lặp kết nối khi RabbitMQ khởi động chậm hơn microservice 10 giây': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Các worker (`RabbitMqTopicConsumerBase` / `RabbitMqConsumerWorker`) log warning và tự retry kết nối thành công mà không làm crash container HTTP API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 81. E2E-IMPORT-0081 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0081 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) (Sau khi import `IDENTITY_INSERT`, người dùng tạo mới Recipe, Tip, Contest, Feedback, Payment).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Sau khi import `IDENTITY_INSERT`, người dùng tạo mới Recipe, Tip, Contest, Feedback, Payment |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: SQL Server cấp ID mới tăng tiếp nối mượt mà, không bao giờ đụng độ `Violation of PRIMARY KEY constraint` với các ID lịch sử đã import. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 82. E2E-IMPORT-0082 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0082 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) (Sau khi import `IDENTITY_INSERT`, người dùng tạo mới Recipe, Tip, Contest, Feedback, Payment).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Sau khi import `IDENTITY_INSERT`, người dùng tạo mới Recipe, Tip, Contest, Feedback, Payment |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: SQL Server cấp ID mới tăng tiếp nối mượt mà, không bao giờ đụng độ `Violation of PRIMARY KEY constraint` với các ID lịch sử đã import. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 83. E2E-IMPORT-0083 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0083 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) (Sau khi import `IDENTITY_INSERT`, người dùng tạo mới Recipe, Tip, Contest, Feedback, Payment).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Sau khi import `IDENTITY_INSERT`, người dùng tạo mới Recipe, Tip, Contest, Feedback, Payment |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import)': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: SQL Server cấp ID mới tăng tiếp nối mượt mà, không bao giờ đụng độ `Violation of PRIMARY KEY constraint` với các ID lịch sử đã import. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 84. E2E-IMPORT-0084 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0084 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) (Sau khi import `IDENTITY_INSERT`, người dùng tạo mới Recipe, Tip, Contest, Feedback, Payment).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Sau khi import `IDENTITY_INSERT`, người dùng tạo mới Recipe, Tip, Contest, Feedback, Payment |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import)': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: SQL Server cấp ID mới tăng tiếp nối mượt mà, không bao giờ đụng độ `Violation of PRIMARY KEY constraint` với các ID lịch sử đã import. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 85. E2E-IMPORT-0085 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0085 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) [E2E-IMPORT-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import) (Sau khi import `IDENTITY_INSERT`, người dùng tạo mới Recipe, Tip, Contest, Feedback, Payment).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Sau khi import `IDENTITY_INSERT`, người dùng tạo mới Recipe, Tip, Contest, Feedback, Payment |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Toàn vẹn tham chiếu ID xuyên service sau khi Import + Tạo mới bản ghi tiếp nối (`IDENT_CURRENT` tự tăng tiếp từ ID lớn nhất đã import)': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: SQL Server cấp ID mới tăng tiếp nối mượt mà, không bao giờ đụng độ `Violation of PRIMARY KEY constraint` với các ID lịch sử đã import. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 86. E2E-IMPORT-0086 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0086 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! (Đối chiếu `docker-compose.yml` (`ports` vs `expose`)).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Đối chiếu `docker-compose.yml` (`ports` vs `expose`) |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Bên ngoài không thể gọi thẳng vào `payment-service:5005` hay `sqlserver:1433` để vượt mặt Gateway trong cấu hình production `docker-compose.yml`. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 87. E2E-IMPORT-0087 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0087 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! (Đối chiếu `docker-compose.yml` (`ports` vs `expose`)).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Đối chiếu `docker-compose.yml` (`ports` vs `expose`) |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Bên ngoài không thể gọi thẳng vào `payment-service:5005` hay `sqlserver:1433` để vượt mặt Gateway trong cấu hình production `docker-compose.yml`. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 88. E2E-IMPORT-0088 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0088 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! (Đối chiếu `docker-compose.yml` (`ports` vs `expose`)).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Đối chiếu `docker-compose.yml` (`ports` vs `expose`) |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ!': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Bên ngoài không thể gọi thẳng vào `payment-service:5005` hay `sqlserver:1433` để vượt mặt Gateway trong cấu hình production `docker-compose.yml`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 89. E2E-IMPORT-0089 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0089 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! (Đối chiếu `docker-compose.yml` (`ports` vs `expose`)).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Đối chiếu `docker-compose.yml` (`ports` vs `expose`) |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ!': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Bên ngoài không thể gọi thẳng vào `payment-service:5005` hay `sqlserver:1433` để vượt mặt Gateway trong cấu hình production `docker-compose.yml`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 90. E2E-IMPORT-0090 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0090 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! [E2E-IMPORT-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ! (Đối chiếu `docker-compose.yml` (`ports` vs `expose`)).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Đối chiếu `docker-compose.yml` (`ports` vs `expose`) |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Kiểm chứng Cô lập Mạng Docker (`jamesthew-internal-net`): Chỉ `frontend` (:3000) và `gateway` (:8000) mở cổng ra host production; các cổng nội bộ `:5000..:5008`, `1433`, `6379`, `5672` chỉ dùng `expose` nội bộ!': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Bên ngoài không thể gọi thẳng vào `payment-service:5005` hay `sqlserver:1433` để vượt mặt Gateway trong cấu hình production `docker-compose.yml`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 91. E2E-IMPORT-0091 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0091 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) (Tạo tài khoản & công thức mới -> `docker compose down` -> `docker compose up -d`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Tạo tài khoản & công thức mới -> `docker compose down` -> `docker compose up -d` |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Tài khoản mới, gói hội viên, công thức và các bản tin RabbitMQ durable đều còn nguyên vẹn 100%. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 92. E2E-IMPORT-0092 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0092 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) (Tạo tài khoản & công thức mới -> `docker compose down` -> `docker compose up -d`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Tạo tài khoản & công thức mới -> `docker compose down` -> `docker compose up -d` |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Tài khoản mới, gói hội viên, công thức và các bản tin RabbitMQ durable đều còn nguyên vẹn 100%. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 93. E2E-IMPORT-0093 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0093 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) (Tạo tài khoản & công thức mới -> `docker compose down` -> `docker compose up -d`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Tạo tài khoản & công thức mới -> `docker compose down` -> `docker compose up -d` |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`)': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Tài khoản mới, gói hội viên, công thức và các bản tin RabbitMQ durable đều còn nguyên vẹn 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 94. E2E-IMPORT-0094 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0094 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) (Tạo tài khoản & công thức mới -> `docker compose down` -> `docker compose up -d`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Tạo tài khoản & công thức mới -> `docker compose down` -> `docker compose up -d` |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`)': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Tài khoản mới, gói hội viên, công thức và các bản tin RabbitMQ durable đều còn nguyên vẹn 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 95. E2E-IMPORT-0095 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0095 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) [E2E-IMPORT-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`) (Tạo tài khoản & công thức mới -> `docker compose down` -> `docker compose up -d`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Tạo tài khoản & công thức mới -> `docker compose down` -> `docker compose up -d` |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Bảo toàn dữ liệu bền vững qua Named Volumes (`jamesthew-sqlserver-data`, `jamesthew-redis-data`, `jamesthew-rabbitmq-data`) khi `docker compose down` và `up` lại (không có `-v`)': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Tài khoản mới, gói hội viên, công thức và các bản tin RabbitMQ durable đều còn nguyên vẹn 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 96. E2E-IMPORT-0096 — Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0096 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Boot Lần đầu trên Volume Sạch (Fresh Clean Install)] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)': Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)).<br>2. Thực thi và quan sát kịch bản: Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong (Duyệt `/`, `/login`, `/register`, `/recipes`, `/recipes/{id}`, `/tips`, `/contests`, `/announcements`, `/faqs`, `/feedback`, `/admin`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Boot Lần đầu trên Volume Sạch (Fresh Clean Install)' (Empty SQL/Redis/RabbitMQ volumes (`down -v` -> `up -d`)); Duyệt `/`, `/login`, `/register`, `/recipes`, `/recipes/{id}`, `/tips`, `/contests`, `/announcements`, `/faqs`, `/feedback`, `/admin` |
| 8 | **Kết quả mong đợi** | Khi khởi tạo mới hoàn toàn trên volume trống: Tất cả trang tải HTTP 200, hiển thị đầy đủ dữ liệu seed/import (4 danh mục ẩm thực, 7+ FAQs, công thức Free/Paid, cuộc thi), 0 lỗi Console/5xx. Toàn bộ schema EF Core, seed ban đầu và MigrationMarkers được thiết lập sạch từ đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 97. E2E-IMPORT-0097 — Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0097 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn': Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments).<br>2. Thực thi và quan sát kịch bản: Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong (Duyệt `/`, `/login`, `/register`, `/recipes`, `/recipes/{id}`, `/tips`, `/contests`, `/announcements`, `/faqs`, `/feedback`, `/admin`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Nâng cấp từ Database Monolith `JamesThewDb` Đã Có Dữ liệu Lớn' (Pre-populated legacy JamesThewDb with historical users/recipes/contests/payments); Duyệt `/`, `/login`, `/register`, `/recipes`, `/recipes/{id}`, `/tips`, `/contests`, `/announcements`, `/faqs`, `/feedback`, `/admin` |
| 8 | **Kết quả mong đợi** | Khi nâng cấp từ `JamesThewDb` giàu dữ liệu lịch sử: Tất cả trang tải HTTP 200, hiển thị đầy đủ dữ liệu seed/import (4 danh mục ẩm thực, 7+ FAQs, công thức Free/Paid, cuộc thi), 0 lỗi Console/5xx. 100% khóa chính, tham chiếu người dùng và hạn gói hiện hữu được bảo toàn sang DB microservice. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 98. E2E-IMPORT-0098 — Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0098 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)': Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits).<br>2. Thực thi và quan sát kịch bản: Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong (Duyệt `/`, `/login`, `/register`, `/recipes`, `/recipes/{id}`, `/tips`, `/contests`, `/announcements`, `/faqs`, `/feedback`, `/admin`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Rolling Restart Từng Microservice Đang Vận hành (Zero-Duplication)' (Sequential `docker compose restart` on live stack with user edits); Duyệt `/`, `/login`, `/register`, `/recipes`, `/recipes/{id}`, `/tips`, `/contests`, `/announcements`, `/faqs`, `/feedback`, `/admin` |
| 8 | **Kết quả mong đợi** | Khi rolling restart từng service trên hệ thống đang chạy ở kịch bản 'Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong': không phát sinh bản ghi trùng hay ghi đè dữ liệu mới, giữ vững: Tất cả trang tải HTTP 200, hiển thị đầy đủ dữ liệu seed/import (4 danh mục ẩm thực, 7+ FAQs, công thức Free/Paid, cuộc thi), 0 lỗi Console/5xx. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 99. E2E-IMPORT-0099 — Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0099 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)': Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server).<br>2. Thực thi và quan sát kịch bản: Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong (Duyệt `/`, `/login`, `/register`, `/recipes`, `/recipes/{id}`, `/tips`, `/contests`, `/announcements`, `/faqs`, `/feedback`, `/admin`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Khởi động Đồng thời Đa Tiến trình (Concurrency & `sp_getapplock` Contention)' (Parallel multi-instance startup racing on same SQL Server); Duyệt `/`, `/login`, `/register`, `/recipes`, `/recipes/{id}`, `/tips`, `/contests`, `/announcements`, `/faqs`, `/feedback`, `/admin` |
| 8 | **Kết quả mong đợi** | Khi nhiều tiến trình khởi động cạnh tranh đồng thời ở 'Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong': khóa phân tán SQL và kiểm tra marker ngăn chặn mọi lỗi trùng PRIMARY KEY / race condition, đảm bảo: Tất cả trang tải HTTP 200, hiển thị đầy đủ dữ liệu seed/import (4 danh mục ẩm thực, 7+ FAQs, công thức Free/Paid, cuộc thi), 0 lỗi Console/5xx. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |

### 100. E2E-IMPORT-0100 — Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | E2E-IMPORT-0100 |
| 3 | **Tên kiểm thử** | Hành trình Khởi động & Import [Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động] — Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong [E2E-IMPORT-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E khởi động hạ tầng & di trú dữ liệu legacy ở nhánh 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động': Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập topo hạ tầng 'Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit).<br>2. Thực thi và quan sát kịch bản: Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong (Duyệt `/`, `/login`, `/register`, `/recipes`, `/recipes/{id}`, `/tips`, `/contests`, `/announcements`, `/faqs`, `/feedback`, `/admin`).<br>3. Đối chiếu healthcheck, bảng MigrationMarkers, các SQL DBs, Redis, RabbitMQ và giao diện Frontend. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm toán Cấu hình Production, Cô lập Mạng & Đối chiếu Log Khởi động' (Production compose env + structured startup log & port exposure audit); Duyệt `/`, `/login`, `/register`, `/recipes`, `/recipes/{id}`, `/tips`, `/contests`, `/announcements`, `/faqs`, `/feedback`, `/admin` |
| 8 | **Kết quả mong đợi** | Dưới chế độ kiểm toán Production Compose cho 'Smoke Test xuyên suốt toàn bộ 10 trang Frontend ngay sau khi Stack khởi động và Import xong': log khởi động sạch không rò rỉ chuỗi kết nối/mật khẩu, mạng nội bộ cô lập đúng chuẩn và xác nhận: Tất cả trang tải HTTP 200, hiển thị đầy đủ dữ liệu seed/import (4 danh mục ẩm thực, 7+ FAQs, công thức Free/Paid, cuộc thi), 0 lỗi Console/5xx. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: docker-compose.yml health DAG -> backend DbInitializer -> Catalog/Contest/Community/Billing/Payment/Notification Legacy Importers (sp_getapplock, IDENTITY_INSERT, MigrationMarkers) -> Gateway /health -> Frontend verification. |
