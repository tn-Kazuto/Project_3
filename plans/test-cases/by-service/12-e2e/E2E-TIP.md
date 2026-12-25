# E2E-TIP — Hành trình CRUD Mẹo nấu ăn (`/tips`), kiểm soát quyền sở hữu & ranh giới vai trò `TipCreators` (loại trừ `CHEF`)

- **Service / Tầng tích hợp:** `12-e2e` — Hành trình End-to-End xuyên suốt `Frontend SPA + YARP API Gateway + 8 Microservices + SQL/Redis/RabbitMQ`
- **Chuỗi thành phần tham gia:** `RecipesPage (initialTab='tips')`, `MyRecipesPage`, `AdminTipsTab` -> Gateway -> `catalog-service:5003` (`/api/tips`, `/api/v1/tips`) -> Outbox `tip.published` -> `NotificationEventProcessor`
- **Mã nguồn đối chiếu:** `shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs`, `services/catalog/Services/TipCatalogService.cs`, `frontend/src/pages/member/MyRecipesPage.jsx`
- **Fixture & Topo kiểm thử:** Kiểm toán `CHEF` bấm tạo Tip trên `/chef` bị `catalog-service` chặn `403` theo `TipCreators = ADMIN,MEMBER`; chống IDOR sửa/xóa chéo giữa các Member; xem trước 30% trong modal cho Guest.
- **Tổng số test case:** **100** (`Critical`: 55 · `Major`: 40 · `Minor`: 5)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường Compose tích hợp.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `E2E-TIP-0001` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0001] | Critical | Untested |
| 2 | `E2E-TIP-0002` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0002] | Critical | Untested |
| 3 | `E2E-TIP-0003` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0003] | Critical | Untested |
| 4 | `E2E-TIP-0004` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0004] | Critical | Untested |
| 5 | `E2E-TIP-0005` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0005] | Critical | Untested |
| 6 | `E2E-TIP-0006` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0006] | Critical | Untested |
| 7 | `E2E-TIP-0007` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0007] | Critical | Untested |
| 8 | `E2E-TIP-0008` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0008] | Critical | Untested |
| 9 | `E2E-TIP-0009` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0009] | Critical | Untested |
| 10 | `E2E-TIP-0010` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0010] | Critical | Untested |
| 11 | `E2E-TIP-0011` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0011] | Critical | Untested |
| 12 | `E2E-TIP-0012` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0012] | Critical | Untested |
| 13 | `E2E-TIP-0013` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0013] | Critical | Untested |
| 14 | `E2E-TIP-0014` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0014] | Critical | Untested |
| 15 | `E2E-TIP-0015` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0015] | Critical | Untested |
| 16 | `E2E-TIP-0016` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0016] | Critical | Untested |
| 17 | `E2E-TIP-0017` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0017] | Critical | Untested |
| 18 | `E2E-TIP-0018` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0018] | Critical | Untested |
| 19 | `E2E-TIP-0019` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0019] | Critical | Untested |
| 20 | `E2E-TIP-0020` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0020] | Critical | Untested |
| 21 | `E2E-TIP-0021` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0021] | Critical | Untested |
| 22 | `E2E-TIP-0022` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0022] | Critical | Untested |
| 23 | `E2E-TIP-0023` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0023] | Critical | Untested |
| 24 | `E2E-TIP-0024` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0024] | Critical | Untested |
| 25 | `E2E-TIP-0025` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0025] | Critical | Untested |
| 26 | `E2E-TIP-0026` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0026] | Critical | Untested |
| 27 | `E2E-TIP-0027` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0027] | Critical | Untested |
| 28 | `E2E-TIP-0028` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0028] | Critical | Untested |
| 29 | `E2E-TIP-0029` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0029] | Critical | Untested |
| 30 | `E2E-TIP-0030` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0030] | Critical | Untested |
| 31 | `E2E-TIP-0031` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0031] | Critical | Untested |
| 32 | `E2E-TIP-0032` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0032] | Critical | Untested |
| 33 | `E2E-TIP-0033` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0033] | Critical | Untested |
| 34 | `E2E-TIP-0034` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0034] | Critical | Untested |
| 35 | `E2E-TIP-0035` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0035] | Critical | Untested |
| 36 | `E2E-TIP-0036` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0036] | Critical | Untested |
| 37 | `E2E-TIP-0037` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0037] | Critical | Untested |
| 38 | `E2E-TIP-0038` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0038] | Critical | Untested |
| 39 | `E2E-TIP-0039` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0039] | Critical | Untested |
| 40 | `E2E-TIP-0040` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0040] | Critical | Untested |
| 41 | `E2E-TIP-0041` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0041] | Major | Untested |
| 42 | `E2E-TIP-0042` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0042] | Major | Untested |
| 43 | `E2E-TIP-0043` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0043] | Major | Untested |
| 44 | `E2E-TIP-0044` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0044] | Major | Untested |
| 45 | `E2E-TIP-0045` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0045] | Major | Untested |
| 46 | `E2E-TIP-0046` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0046] | Critical | Untested |
| 47 | `E2E-TIP-0047` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0047] | Critical | Untested |
| 48 | `E2E-TIP-0048` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0048] | Critical | Untested |
| 49 | `E2E-TIP-0049` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0049] | Critical | Untested |
| 50 | `E2E-TIP-0050` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0050] | Critical | Untested |
| 51 | `E2E-TIP-0051` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0051] | Major | Untested |
| 52 | `E2E-TIP-0052` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0052] | Major | Untested |
| 53 | `E2E-TIP-0053` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0053] | Major | Untested |
| 54 | `E2E-TIP-0054` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0054] | Major | Untested |
| 55 | `E2E-TIP-0055` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0055] | Major | Untested |
| 56 | `E2E-TIP-0056` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0056] | Major | Untested |
| 57 | `E2E-TIP-0057` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0057] | Major | Untested |
| 58 | `E2E-TIP-0058` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0058] | Major | Untested |
| 59 | `E2E-TIP-0059` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0059] | Major | Untested |
| 60 | `E2E-TIP-0060` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0060] | Major | Untested |
| 61 | `E2E-TIP-0061` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0061] | Major | Untested |
| 62 | `E2E-TIP-0062` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0062] | Major | Untested |
| 63 | `E2E-TIP-0063` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0063] | Major | Untested |
| 64 | `E2E-TIP-0064` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0064] | Major | Untested |
| 65 | `E2E-TIP-0065` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0065] | Major | Untested |
| 66 | `E2E-TIP-0066` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0066] | Major | Untested |
| 67 | `E2E-TIP-0067` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0067] | Major | Untested |
| 68 | `E2E-TIP-0068` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0068] | Major | Untested |
| 69 | `E2E-TIP-0069` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0069] | Major | Untested |
| 70 | `E2E-TIP-0070` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0070] | Major | Untested |
| 71 | `E2E-TIP-0071` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0071] | Minor | Untested |
| 72 | `E2E-TIP-0072` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0072] | Minor | Untested |
| 73 | `E2E-TIP-0073` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0073] | Minor | Untested |
| 74 | `E2E-TIP-0074` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0074] | Minor | Untested |
| 75 | `E2E-TIP-0075` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0075] | Minor | Untested |
| 76 | `E2E-TIP-0076` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0076] | Major | Untested |
| 77 | `E2E-TIP-0077` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0077] | Major | Untested |
| 78 | `E2E-TIP-0078` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0078] | Major | Untested |
| 79 | `E2E-TIP-0079` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0079] | Major | Untested |
| 80 | `E2E-TIP-0080` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0080] | Major | Untested |
| 81 | `E2E-TIP-0081` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0081] | Critical | Untested |
| 82 | `E2E-TIP-0082` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0082] | Critical | Untested |
| 83 | `E2E-TIP-0083` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0083] | Critical | Untested |
| 84 | `E2E-TIP-0084` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0084] | Critical | Untested |
| 85 | `E2E-TIP-0085` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0085] | Critical | Untested |
| 86 | `E2E-TIP-0086` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0086] | Critical | Untested |
| 87 | `E2E-TIP-0087` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0087] | Critical | Untested |
| 88 | `E2E-TIP-0088` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0088] | Critical | Untested |
| 89 | `E2E-TIP-0089` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0089] | Critical | Untested |
| 90 | `E2E-TIP-0090` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0090] | Critical | Untested |
| 91 | `E2E-TIP-0091` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0091] | Major | Untested |
| 92 | `E2E-TIP-0092` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0092] | Major | Untested |
| 93 | `E2E-TIP-0093` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0093] | Major | Untested |
| 94 | `E2E-TIP-0094` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0094] | Major | Untested |
| 95 | `E2E-TIP-0095` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0095] | Major | Untested |
| 96 | `E2E-TIP-0096` | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0096] | Major | Untested |
| 97 | `E2E-TIP-0097` | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0097] | Major | Untested |
| 98 | `E2E-TIP-0098` | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0098] | Major | Untested |
| 99 | `E2E-TIP-0099` | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0099] | Major | Untested |
| 100 | `E2E-TIP-0100` | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. E2E-TIP-0001 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0001 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` (role=MEMBER; title='Bí quyết giữ màu rau xanh', IsFree=true) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); role=MEMBER; title='Bí quyết giữ màu rau xanh', IsFree=true |
| 8 | **Kết quả mong đợi** | HTTP 201 Created trên `catalog-service:5003`; cache Redis được xóa; mở `/tips` thấy ngay thẻ mẹo mới kèm đúng `AuthorName`. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 2. E2E-TIP-0002 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0002 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` (role=MEMBER; title='Bí quyết giữ màu rau xanh', IsFree=true) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); role=MEMBER; title='Bí quyết giữ màu rau xanh', IsFree=true |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips`': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: HTTP 201 Created trên `catalog-service:5003`; cache Redis được xóa; mở `/tips` thấy ngay thẻ mẹo mới kèm đúng `AuthorName`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 3. E2E-TIP-0003 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0003 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` (role=MEMBER; title='Bí quyết giữ màu rau xanh', IsFree=true) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); role=MEMBER; title='Bí quyết giữ màu rau xanh', IsFree=true |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips`' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: HTTP 201 Created trên `catalog-service:5003`; cache Redis được xóa; mở `/tips` thấy ngay thẻ mẹo mới kèm đúng `AuthorName`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 4. E2E-TIP-0004 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0004 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` (role=MEMBER; title='Bí quyết giữ màu rau xanh', IsFree=true) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); role=MEMBER; title='Bí quyết giữ màu rau xanh', IsFree=true |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips`' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: HTTP 201 Created trên `catalog-service:5003`; cache Redis được xóa; mở `/tips` thấy ngay thẻ mẹo mới kèm đúng `AuthorName`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 5. E2E-TIP-0005 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0005 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` [E2E-TIP-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Member tạo mới Mẹo nấu ăn (`POST /api/tips`) từ `/my-recipes` (tab Tips) và hiển thị ngay trên `/tips` (role=MEMBER; title='Bí quyết giữ màu rau xanh', IsFree=true) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); role=MEMBER; title='Bí quyết giữ màu rau xanh', IsFree=true |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: HTTP 201 Created trên `catalog-service:5003`; cache Redis được xóa; mở `/tips` thấy ngay thẻ mẹo mới kèm đúng `AuthorName`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 6. E2E-TIP-0006 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0006 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` (role=ADMIN; IsFree=false; nội dung 6 câu chuyên sâu) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); role=ADMIN; IsFree=false; nội dung 6 câu chuyên sâu |
| 8 | **Kết quả mong đợi** | Member Active đọc được 100% trong modal; Guest mở trên `/tips` chỉ nhận được 30% nội dung + `PreviewGateCard`. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 7. E2E-TIP-0007 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0007 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` (role=ADMIN; IsFree=false; nội dung 6 câu chuyên sâu) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); role=ADMIN; IsFree=false; nội dung 6 câu chuyên sâu |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips`': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Member Active đọc được 100% trong modal; Guest mở trên `/tips` chỉ nhận được 30% nội dung + `PreviewGateCard`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 8. E2E-TIP-0008 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0008 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` (role=ADMIN; IsFree=false; nội dung 6 câu chuyên sâu) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); role=ADMIN; IsFree=false; nội dung 6 câu chuyên sâu |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips`' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Member Active đọc được 100% trong modal; Guest mở trên `/tips` chỉ nhận được 30% nội dung + `PreviewGateCard`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 9. E2E-TIP-0009 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0009 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` (role=ADMIN; IsFree=false; nội dung 6 câu chuyên sâu) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); role=ADMIN; IsFree=false; nội dung 6 câu chuyên sâu |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips`' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Member Active đọc được 100% trong modal; Guest mở trên `/tips` chỉ nhận được 30% nội dung + `PreviewGateCard`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 10. E2E-TIP-0010 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0010 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` [E2E-TIP-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Admin tạo mới Mẹo nấu ăn trả phí (`IsFree=false`) từ `/admin?tab=tips` và kiểm chứng khóa 30% cho Guest trên `/tips` (role=ADMIN; IsFree=false; nội dung 6 câu chuyên sâu) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); role=ADMIN; IsFree=false; nội dung 6 câu chuyên sâu |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Member Active đọc được 100% trong modal; Guest mở trên `/tips` chỉ nhận được 30% nội dung + `PreviewGateCard`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 11. E2E-TIP-0011 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0011 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! (Đăng nhập `CHEF` -> mở `/chef` -> chuyển sang tab Tips -> bấm tạo Tip mới) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Đăng nhập `CHEF` -> mở `/chef` -> chuyển sang tab Tips -> bấm tạo Tip mới |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: `catalog-service` áp dụng `TipCreators = "ADMIN,MEMBER"` (loại trừ `CHEF` theo SRS) nên trả `403 Forbidden`; UI hiển thị thông báo lỗi mà không crash và không ghi bẩn DB. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 12. E2E-TIP-0012 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0012 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! (Đăng nhập `CHEF` -> mở `/chef` -> chuyển sang tab Tips -> bấm tạo Tip mới) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Đăng nhập `CHEF` -> mở `/chef` -> chuyển sang tab Tips -> bấm tạo Tip mới |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip!': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Kiểm toán Senior QA: `catalog-service` áp dụng `TipCreators = "ADMIN,MEMBER"` (loại trừ `CHEF` theo SRS) nên trả `403 Forbidden`; UI hiển thị thông báo lỗi mà không crash và không ghi bẩn DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 13. E2E-TIP-0013 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0013 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! (Đăng nhập `CHEF` -> mở `/chef` -> chuyển sang tab Tips -> bấm tạo Tip mới) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Đăng nhập `CHEF` -> mở `/chef` -> chuyển sang tab Tips -> bấm tạo Tip mới |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip!' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Kiểm toán Senior QA: `catalog-service` áp dụng `TipCreators = "ADMIN,MEMBER"` (loại trừ `CHEF` theo SRS) nên trả `403 Forbidden`; UI hiển thị thông báo lỗi mà không crash và không ghi bẩn DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 14. E2E-TIP-0014 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0014 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! (Đăng nhập `CHEF` -> mở `/chef` -> chuyển sang tab Tips -> bấm tạo Tip mới) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Đăng nhập `CHEF` -> mở `/chef` -> chuyển sang tab Tips -> bấm tạo Tip mới |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip!' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Kiểm toán Senior QA: `catalog-service` áp dụng `TipCreators = "ADMIN,MEMBER"` (loại trừ `CHEF` theo SRS) nên trả `403 Forbidden`; UI hiển thị thông báo lỗi mà không crash và không ghi bẩn DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 15. E2E-TIP-0015 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0015 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! [E2E-TIP-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Kiểm toán Phân quyền Đa tầng cho `CHEF`: UI `/chef` hiển thị tab Tips nhưng `AppConstants.RoleGroups.TipCreators` (`ADMIN,MEMBER`) chặn `CHEF` tạo Tip! (Đăng nhập `CHEF` -> mở `/chef` -> chuyển sang tab Tips -> bấm tạo Tip mới) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Đăng nhập `CHEF` -> mở `/chef` -> chuyển sang tab Tips -> bấm tạo Tip mới |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Kiểm toán Senior QA: `catalog-service` áp dụng `TipCreators = "ADMIN,MEMBER"` (loại trừ `CHEF` theo SRS) nên trả `403 Forbidden`; UI hiển thị thông báo lỗi mà không crash và không ghi bẩn DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 16. E2E-TIP-0016 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0016 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` (Không gửi Bearer token) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Không gửi Bearer token |
| 8 | **Kết quả mong đợi** | Trả 401 Unauthorized; không có thay đổi trong `CatalogDbContext.Tips`. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 17. E2E-TIP-0017 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0017 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` (Không gửi Bearer token) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Không gửi Bearer token |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized`': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Trả 401 Unauthorized; không có thay đổi trong `CatalogDbContext.Tips`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 18. E2E-TIP-0018 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0018 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` (Không gửi Bearer token) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Không gửi Bearer token |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized`' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Trả 401 Unauthorized; không có thay đổi trong `CatalogDbContext.Tips`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 19. E2E-TIP-0019 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0019 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` (Không gửi Bearer token) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Không gửi Bearer token |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized`' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Trả 401 Unauthorized; không có thay đổi trong `CatalogDbContext.Tips`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 20. E2E-TIP-0020 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0020 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` [E2E-TIP-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Guest chưa đăng nhập gọi `POST/PUT/DELETE /api/tips` qua Gateway bị chặn `401 Unauthorized` (Không gửi Bearer token) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Không gửi Bearer token |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Trả 401 Unauthorized; không có thay đổi trong `CatalogDbContext.Tips`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 21. E2E-TIP-0021 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0021 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo (Member A có 2 tips, Member B có 3 tips) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Member A có 2 tips, Member B có 3 tips |
| 8 | **Kết quả mong đợi** | Member A mở `/my-recipes` tab Tips chỉ nhận đúng 2 tips của Member A, không bao giờ lộ bài của Member B. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 22. E2E-TIP-0022 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0022 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo (Member A có 2 tips, Member B có 3 tips) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Member A có 2 tips, Member B có 3 tips |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Member A mở `/my-recipes` tab Tips chỉ nhận đúng 2 tips của Member A, không bao giờ lộ bài của Member B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 23. E2E-TIP-0023 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0023 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo (Member A có 2 tips, Member B có 3 tips) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Member A có 2 tips, Member B có 3 tips |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Member A mở `/my-recipes` tab Tips chỉ nhận đúng 2 tips của Member A, không bao giờ lộ bài của Member B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 24. E2E-TIP-0024 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0024 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo (Member A có 2 tips, Member B có 3 tips) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Member A có 2 tips, Member B có 3 tips |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Member A mở `/my-recipes` tab Tips chỉ nhận đúng 2 tips của Member A, không bao giờ lộ bài của Member B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 25. E2E-TIP-0025 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0025 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo [E2E-TIP-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Kiểm tra quyền sở hữu Tip (`GET /api/tips/my-tips`): Mỗi Member chỉ nhìn thấy danh sách mẹo do chính mình tạo (Member A có 2 tips, Member B có 3 tips) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Member A có 2 tips, Member B có 3 tips |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Member A mở `/my-recipes` tab Tips chỉ nhận đúng 2 tips của Member A, không bao giờ lộ bài của Member B. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 26. E2E-TIP-0026 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0026 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B (Member A gọi PUT `/api/tips/{tipOfMemberB}`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Member A gọi PUT `/api/tips/{tipOfMemberB}` |
| 8 | **Kết quả mong đợi** | `catalog-service` trả `403 Forbidden`; nội dung gốc của Member B an toàn tuyệt đối. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 27. E2E-TIP-0027 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0027 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B (Member A gọi PUT `/api/tips/{tipOfMemberB}`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Member A gọi PUT `/api/tips/{tipOfMemberB}` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: `catalog-service` trả `403 Forbidden`; nội dung gốc của Member B an toàn tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 28. E2E-TIP-0028 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0028 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B (Member A gọi PUT `/api/tips/{tipOfMemberB}`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Member A gọi PUT `/api/tips/{tipOfMemberB}` |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: `catalog-service` trả `403 Forbidden`; nội dung gốc của Member B an toàn tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 29. E2E-TIP-0029 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0029 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B (Member A gọi PUT `/api/tips/{tipOfMemberB}`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Member A gọi PUT `/api/tips/{tipOfMemberB}` |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: `catalog-service` trả `403 Forbidden`; nội dung gốc của Member B an toàn tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 30. E2E-TIP-0030 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0030 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B [E2E-TIP-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Chống IDOR khi Sửa (`PUT /api/tips/{id}`): Member A không thể sửa nội dung hoặc đổi `IsFree` trên mẹo của Member B (Member A gọi PUT `/api/tips/{tipOfMemberB}`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Member A gọi PUT `/api/tips/{tipOfMemberB}` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: `catalog-service` trả `403 Forbidden`; nội dung gốc của Member B an toàn tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 31. E2E-TIP-0031 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0031 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin (Member A gọi DELETE `/api/tips/{tipOfAdmin}`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Member A gọi DELETE `/api/tips/{tipOfAdmin}` |
| 8 | **Kết quả mong đợi** | `catalog-service` trả `403 Forbidden`; bản ghi vẫn còn nguyên trên `/tips`. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 32. E2E-TIP-0032 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0032 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin (Member A gọi DELETE `/api/tips/{tipOfAdmin}`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Member A gọi DELETE `/api/tips/{tipOfAdmin}` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: `catalog-service` trả `403 Forbidden`; bản ghi vẫn còn nguyên trên `/tips`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 33. E2E-TIP-0033 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0033 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin (Member A gọi DELETE `/api/tips/{tipOfAdmin}`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Member A gọi DELETE `/api/tips/{tipOfAdmin}` |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: `catalog-service` trả `403 Forbidden`; bản ghi vẫn còn nguyên trên `/tips`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 34. E2E-TIP-0034 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0034 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin (Member A gọi DELETE `/api/tips/{tipOfAdmin}`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Member A gọi DELETE `/api/tips/{tipOfAdmin}` |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: `catalog-service` trả `403 Forbidden`; bản ghi vẫn còn nguyên trên `/tips`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 35. E2E-TIP-0035 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0035 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin [E2E-TIP-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Chống IDOR khi Xóa (`DELETE /api/tips/{id}`): Member A không thể xóa mẹo của Member B hay của Admin (Member A gọi DELETE `/api/tips/{tipOfAdmin}`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Member A gọi DELETE `/api/tips/{tipOfAdmin}` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: `catalog-service` trả `403 Forbidden`; bản ghi vẫn còn nguyên trên `/tips`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 36. E2E-TIP-0036 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0036 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` (Member A sửa tiêu đề & nội dung mẹo của mình) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Member A sửa tiêu đề & nội dung mẹo của mình |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; Redis cache được làm mới; mở `/tips` thấy ngay tiêu đề & nội dung mới. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 37. E2E-TIP-0037 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0037 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` (Member A sửa tiêu đề & nội dung mẹo của mình) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Member A sửa tiêu đề & nội dung mẹo của mình |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips`': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: HTTP 200 OK; Redis cache được làm mới; mở `/tips` thấy ngay tiêu đề & nội dung mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 38. E2E-TIP-0038 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0038 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` (Member A sửa tiêu đề & nội dung mẹo của mình) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Member A sửa tiêu đề & nội dung mẹo của mình |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips`' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: HTTP 200 OK; Redis cache được làm mới; mở `/tips` thấy ngay tiêu đề & nội dung mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 39. E2E-TIP-0039 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0039 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` (Member A sửa tiêu đề & nội dung mẹo của mình) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Member A sửa tiêu đề & nội dung mẹo của mình |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips`' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: HTTP 200 OK; Redis cache được làm mới; mở `/tips` thấy ngay tiêu đề & nội dung mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 40. E2E-TIP-0040 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0040 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` [E2E-TIP-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Chủ sở hữu Member sửa thành công mẹo của chính mình (`PUT /api/tips/{id}`) và cập nhật ngay trên `/tips` (Member A sửa tiêu đề & nội dung mẹo của mình) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Member A sửa tiêu đề & nội dung mẹo của mình |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: HTTP 200 OK; Redis cache được làm mới; mở `/tips` thấy ngay tiêu đề & nội dung mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 41. E2E-TIP-0041 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0041 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) (Member A xác nhận xóa trên `/my-recipes`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Member A xác nhận xóa trên `/my-recipes` |
| 8 | **Kết quả mong đợi** | HTTP 200/204; mẹo biến mất khỏi `/my-recipes` và `/tips`; gọi `GET /api/tips/{id}` trả 404. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 42. E2E-TIP-0042 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0042 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) (Member A xác nhận xóa trên `/my-recipes`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Member A xác nhận xóa trên `/my-recipes` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`)': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: HTTP 200/204; mẹo biến mất khỏi `/my-recipes` và `/tips`; gọi `GET /api/tips/{id}` trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 43. E2E-TIP-0043 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0043 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) (Member A xác nhận xóa trên `/my-recipes`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Member A xác nhận xóa trên `/my-recipes` |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`)' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: HTTP 200/204; mẹo biến mất khỏi `/my-recipes` và `/tips`; gọi `GET /api/tips/{id}` trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 44. E2E-TIP-0044 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0044 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) (Member A xác nhận xóa trên `/my-recipes`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Member A xác nhận xóa trên `/my-recipes` |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`)' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: HTTP 200/204; mẹo biến mất khỏi `/my-recipes` và `/tips`; gọi `GET /api/tips/{id}` trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 45. E2E-TIP-0045 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0045 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) [E2E-TIP-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Chủ sở hữu Member xóa thành công mẹo của chính mình (`DELETE /api/tips/{id}`) (Member A xác nhận xóa trên `/my-recipes`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Member A xác nhận xóa trên `/my-recipes` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: HTTP 200/204; mẹo biến mất khỏi `/my-recipes` và `/tips`; gọi `GET /api/tips/{id}` trả 404. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 46. E2E-TIP-0046 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0046 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` (ADMIN thao tác PUT & DELETE trên mẹo của Member A) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); ADMIN thao tác PUT & DELETE trên mẹo của Member A |
| 8 | **Kết quả mong đợi** | Thành công 200; bảng phân trang Admin và bộ đếm `tipFreeCount` / `tipMemberCount` cập nhật chuẩn xác. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 47. E2E-TIP-0047 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0047 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` (ADMIN thao tác PUT & DELETE trên mẹo của Member A) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); ADMIN thao tác PUT & DELETE trên mẹo của Member A |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips`': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Thành công 200; bảng phân trang Admin và bộ đếm `tipFreeCount` / `tipMemberCount` cập nhật chuẩn xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 48. E2E-TIP-0048 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0048 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` (ADMIN thao tác PUT & DELETE trên mẹo của Member A) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); ADMIN thao tác PUT & DELETE trên mẹo của Member A |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips`' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Thành công 200; bảng phân trang Admin và bộ đếm `tipFreeCount` / `tipMemberCount` cập nhật chuẩn xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 49. E2E-TIP-0049 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0049 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` (ADMIN thao tác PUT & DELETE trên mẹo của Member A) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); ADMIN thao tác PUT & DELETE trên mẹo của Member A |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips`' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Thành công 200; bảng phân trang Admin và bộ đếm `tipFreeCount` / `tipMemberCount` cập nhật chuẩn xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 50. E2E-TIP-0050 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0050 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` [E2E-TIP-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Quyền quản trị ADMIN: Sửa và xóa bất kỳ mẹo nào của Member từ `/admin?tab=tips` (ADMIN thao tác PUT & DELETE trên mẹo của Member A) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); ADMIN thao tác PUT & DELETE trên mẹo của Member A |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Thành công 200; bảng phân trang Admin và bộ đếm `tipFreeCount` / `tipMemberCount` cập nhật chuẩn xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 51. E2E-TIP-0051 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0051 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` (Tạo Tip mới -> theo dõi Outbox Catalog -> RabbitMQ `jamesthew.events` -> `NotificationDbContext`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Tạo Tip mới -> theo dõi Outbox Catalog -> RabbitMQ `jamesthew.events` -> `NotificationDbContext` |
| 8 | **Kết quả mong đợi** | Sự kiện `tip.published` được publish kèm `BasicProperties.MessageId`, tiêu thụ đúng 1 lần mà không vào DLQ. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 52. E2E-TIP-0052 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0052 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` (Tạo Tip mới -> theo dõi Outbox Catalog -> RabbitMQ `jamesthew.events` -> `NotificationDbContext`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Tạo Tip mới -> theo dõi Outbox Catalog -> RabbitMQ `jamesthew.events` -> `NotificationDbContext` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync`': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Sự kiện `tip.published` được publish kèm `BasicProperties.MessageId`, tiêu thụ đúng 1 lần mà không vào DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 53. E2E-TIP-0053 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0053 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` (Tạo Tip mới -> theo dõi Outbox Catalog -> RabbitMQ `jamesthew.events` -> `NotificationDbContext`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Tạo Tip mới -> theo dõi Outbox Catalog -> RabbitMQ `jamesthew.events` -> `NotificationDbContext` |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync`' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Sự kiện `tip.published` được publish kèm `BasicProperties.MessageId`, tiêu thụ đúng 1 lần mà không vào DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 54. E2E-TIP-0054 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0054 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` (Tạo Tip mới -> theo dõi Outbox Catalog -> RabbitMQ `jamesthew.events` -> `NotificationDbContext`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Tạo Tip mới -> theo dõi Outbox Catalog -> RabbitMQ `jamesthew.events` -> `NotificationDbContext` |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync`' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Sự kiện `tip.published` được publish kèm `BasicProperties.MessageId`, tiêu thụ đúng 1 lần mà không vào DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 55. E2E-TIP-0055 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0055 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` [E2E-TIP-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Phát sự kiện Outbox `tip.published` khi xuất bản mẹo mới -> `notification-service` xử lý tại `NotificationEventProcessor.ProcessTipPublishedAsync` (Tạo Tip mới -> theo dõi Outbox Catalog -> RabbitMQ `jamesthew.events` -> `NotificationDbContext`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Tạo Tip mới -> theo dõi Outbox Catalog -> RabbitMQ `jamesthew.events` -> `NotificationDbContext` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Sự kiện `tip.published` được publish kèm `BasicProperties.MessageId`, tiêu thụ đúng 1 lần mà không vào DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 56. E2E-TIP-0056 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0056 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) (Phát lại cùng `MessageId` / `eventKey` của `tip.published`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Phát lại cùng `MessageId` / `eventKey` của `tip.published` |
| 8 | **Kết quả mong đợi** | `NotificationService` không tạo thông báo trùng lặp cho người nhận. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 57. E2E-TIP-0057 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0057 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) (Phát lại cùng `MessageId` / `eventKey` của `tip.published`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Phát lại cùng `MessageId` / `eventKey` của `tip.published` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery)': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: `NotificationService` không tạo thông báo trùng lặp cho người nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 58. E2E-TIP-0058 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0058 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) (Phát lại cùng `MessageId` / `eventKey` của `tip.published`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Phát lại cùng `MessageId` / `eventKey` của `tip.published` |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery)' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: `NotificationService` không tạo thông báo trùng lặp cho người nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 59. E2E-TIP-0059 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0059 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) (Phát lại cùng `MessageId` / `eventKey` của `tip.published`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Phát lại cùng `MessageId` / `eventKey` của `tip.published` |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery)' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: `NotificationService` không tạo thông báo trùng lặp cho người nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 60. E2E-TIP-0060 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0060 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) [E2E-TIP-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Khử trùng lặp sự kiện `tip.published` khi RabbitMQ giao lại bản tin (At-Least-Once Redelivery) (Phát lại cùng `MessageId` / `eventKey` của `tip.published`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Phát lại cùng `MessageId` / `eventKey` của `tip.published` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: `NotificationService` không tạo thông báo trùng lặp cho người nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 61. E2E-TIP-0061 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0061 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` (Seed 25 mẹo tiếng Việt -> tìm kiếm `'nước dùng'` và chuyển trang 1 -> 2 -> 3) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Seed 25 mẹo tiếng Việt -> tìm kiếm `'nước dùng'` và chuyển trang 1 -> 2 -> 3 |
| 8 | **Kết quả mong đợi** | Debounce 300ms gọi đúng query UTF-8; phân trang trả đúng tập bản ghi không trùng, không sót. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 62. E2E-TIP-0062 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0062 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` (Seed 25 mẹo tiếng Việt -> tìm kiếm `'nước dùng'` và chuyển trang 1 -> 2 -> 3) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Seed 25 mẹo tiếng Việt -> tìm kiếm `'nước dùng'` và chuyển trang 1 -> 2 -> 3 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged`': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Debounce 300ms gọi đúng query UTF-8; phân trang trả đúng tập bản ghi không trùng, không sót. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 63. E2E-TIP-0063 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0063 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` (Seed 25 mẹo tiếng Việt -> tìm kiếm `'nước dùng'` và chuyển trang 1 -> 2 -> 3) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Seed 25 mẹo tiếng Việt -> tìm kiếm `'nước dùng'` và chuyển trang 1 -> 2 -> 3 |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged`' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Debounce 300ms gọi đúng query UTF-8; phân trang trả đúng tập bản ghi không trùng, không sót. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 64. E2E-TIP-0064 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0064 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` (Seed 25 mẹo tiếng Việt -> tìm kiếm `'nước dùng'` và chuyển trang 1 -> 2 -> 3) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Seed 25 mẹo tiếng Việt -> tìm kiếm `'nước dùng'` và chuyển trang 1 -> 2 -> 3 |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged`' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Debounce 300ms gọi đúng query UTF-8; phân trang trả đúng tập bản ghi không trùng, không sót. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 65. E2E-TIP-0065 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0065 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` [E2E-TIP-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Tìm kiếm từ khóa có dấu tiếng Việt và phân trang xuyên suốt UI `/tips` -> Gateway -> `GET /api/tips` & `/api/tips/paged` (Seed 25 mẹo tiếng Việt -> tìm kiếm `'nước dùng'` và chuyển trang 1 -> 2 -> 3) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Seed 25 mẹo tiếng Việt -> tìm kiếm `'nước dùng'` và chuyển trang 1 -> 2 -> 3 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Debounce 300ms gọi đúng query UTF-8; phân trang trả đúng tập bản ghi không trùng, không sót. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 66. E2E-TIP-0066 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0066 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo (Tạo Tip thuộc danh mục Italian, `IsFree=false` -> lọc Italian + Members trên `/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Tạo Tip thuộc danh mục Italian, `IsFree=false` -> lọc Italian + Members trên `/tips` |
| 8 | **Kết quả mong đợi** | Mẹo vừa tạo xuất hiện ngay trong kết quả lọc. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 67. E2E-TIP-0067 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0067 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo (Tạo Tip thuộc danh mục Italian, `IsFree=false` -> lọc Italian + Members trên `/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Tạo Tip thuộc danh mục Italian, `IsFree=false` -> lọc Italian + Members trên `/tips` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Mẹo vừa tạo xuất hiện ngay trong kết quả lọc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 68. E2E-TIP-0068 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0068 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo (Tạo Tip thuộc danh mục Italian, `IsFree=false` -> lọc Italian + Members trên `/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Tạo Tip thuộc danh mục Italian, `IsFree=false` -> lọc Italian + Members trên `/tips` |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Mẹo vừa tạo xuất hiện ngay trong kết quả lọc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 69. E2E-TIP-0069 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0069 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo (Tạo Tip thuộc danh mục Italian, `IsFree=false` -> lọc Italian + Members trên `/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Tạo Tip thuộc danh mục Italian, `IsFree=false` -> lọc Italian + Members trên `/tips` |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Mẹo vừa tạo xuất hiện ngay trong kết quả lọc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 70. E2E-TIP-0070 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0070 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo [E2E-TIP-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Lọc danh mục (`categoryId`) và tầng quyền (`isFreeOnly`) trên `/tips` khớp với dữ liệu mới vừa tạo (Tạo Tip thuộc danh mục Italian, `IsFree=false` -> lọc Italian + Members trên `/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Tạo Tip thuộc danh mục Italian, `IsFree=false` -> lọc Italian + Members trên `/tips` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Mẹo vừa tạo xuất hiện ngay trong kết quả lọc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 71. E2E-TIP-0071 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0071 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway (Gọi CRUD và đọc danh sách qua cả `/api/tips` và `/api/v1/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Gọi CRUD và đọc danh sách qua cả `/api/tips` và `/api/v1/tips` |
| 8 | **Kết quả mong đợi** | Gateway định tuyến cả hai về `catalog-cluster:5003` với hành vi và quyền hạn đồng nhất. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 72. E2E-TIP-0072 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0072 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway (Gọi CRUD và đọc danh sách qua cả `/api/tips` và `/api/v1/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Gọi CRUD và đọc danh sách qua cả `/api/tips` và `/api/v1/tips` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Gateway định tuyến cả hai về `catalog-cluster:5003` với hành vi và quyền hạn đồng nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 73. E2E-TIP-0073 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0073 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway (Gọi CRUD và đọc danh sách qua cả `/api/tips` và `/api/v1/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Gọi CRUD và đọc danh sách qua cả `/api/tips` và `/api/v1/tips` |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Gateway định tuyến cả hai về `catalog-cluster:5003` với hành vi và quyền hạn đồng nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 74. E2E-TIP-0074 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0074 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway (Gọi CRUD và đọc danh sách qua cả `/api/tips` và `/api/v1/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Gọi CRUD và đọc danh sách qua cả `/api/tips` và `/api/v1/tips` |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Gateway định tuyến cả hai về `catalog-cluster:5003` với hành vi và quyền hạn đồng nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 75. E2E-TIP-0075 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0075 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway [E2E-TIP-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Tương thích route có phiên bản `/api/v1/tips` và không phiên bản `/api/tips` qua YARP Gateway (Gọi CRUD và đọc danh sách qua cả `/api/tips` và `/api/v1/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Gọi CRUD và đọc danh sách qua cả `/api/tips` và `/api/v1/tips` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Gateway định tuyến cả hai về `catalog-cluster:5003` với hành vi và quyền hạn đồng nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 76. E2E-TIP-0076 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0076 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) (Gửi `title=''` hoặc `content='   '`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Gửi `title=''` hoặc `content='   '` |
| 8 | **Kết quả mong đợi** | UI chặn submit; nếu gọi thẳng API qua Gateway nhận `400 Bad Request`, không lưu bản ghi rỗng. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 77. E2E-TIP-0077 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0077 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) (Gửi `title=''` hoặc `content='   '`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Gửi `title=''` hoặc `content='   '` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép)': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: UI chặn submit; nếu gọi thẳng API qua Gateway nhận `400 Bad Request`, không lưu bản ghi rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 78. E2E-TIP-0078 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0078 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) (Gửi `title=''` hoặc `content='   '`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Gửi `title=''` hoặc `content='   '` |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép)' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: UI chặn submit; nếu gọi thẳng API qua Gateway nhận `400 Bad Request`, không lưu bản ghi rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 79. E2E-TIP-0079 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0079 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) (Gửi `title=''` hoặc `content='   '`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Gửi `title=''` hoặc `content='   '` |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép)' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: UI chặn submit; nếu gọi thẳng API qua Gateway nhận `400 Bad Request`, không lưu bản ghi rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 80. E2E-TIP-0080 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0080 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) [E2E-TIP-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Validation dữ liệu Tip ở cả UI và Backend (tiêu đề trống, nội dung trống, tiêu đề vượt độ dài cho phép) (Gửi `title=''` hoặc `content='   '`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Gửi `title=''` hoặc `content='   '` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: UI chặn submit; nếu gọi thẳng API qua Gateway nhận `400 Bad Request`, không lưu bản ghi rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 81. E2E-TIP-0081 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0081 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin (title='Mẹo dao <img src=x onerror=alert(1)>', content='<script>alert(2)</script>') qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); title='Mẹo dao <img src=x onerror=alert(1)>', content='<script>alert(2)</script>' |
| 8 | **Kết quả mong đợi** | Hiển thị văn bản thuần an toàn tuyệt đối trên mọi màn hình. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 82. E2E-TIP-0082 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0082 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin (title='Mẹo dao <img src=x onerror=alert(1)>', content='<script>alert(2)</script>') qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); title='Mẹo dao <img src=x onerror=alert(1)>', content='<script>alert(2)</script>' |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Hiển thị văn bản thuần an toàn tuyệt đối trên mọi màn hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 83. E2E-TIP-0083 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0083 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin (title='Mẹo dao <img src=x onerror=alert(1)>', content='<script>alert(2)</script>') qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); title='Mẹo dao <img src=x onerror=alert(1)>', content='<script>alert(2)</script>' |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Hiển thị văn bản thuần an toàn tuyệt đối trên mọi màn hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 84. E2E-TIP-0084 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0084 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin (title='Mẹo dao <img src=x onerror=alert(1)>', content='<script>alert(2)</script>') qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); title='Mẹo dao <img src=x onerror=alert(1)>', content='<script>alert(2)</script>' |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Hiển thị văn bản thuần an toàn tuyệt đối trên mọi màn hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 85. E2E-TIP-0085 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0085 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin [E2E-TIP-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Bảo vệ XSS trong tiêu đề và nội dung Tip khi hiển thị ở thẻ danh sách, modal xem chi tiết và bảng Admin (title='Mẹo dao <img src=x onerror=alert(1)>', content='<script>alert(2)</script>') qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); title='Mẹo dao <img src=x onerror=alert(1)>', content='<script>alert(2)</script>' |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Hiển thị văn bản thuần an toàn tuyệt đối trên mọi màn hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 86. E2E-TIP-0086 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0086 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại (Dừng `rabbitmq` -> Member tạo Tip -> khởi động lại `rabbitmq`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Dừng `rabbitmq` -> Member tạo Tip -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Tip được lưu cùng `CatalogOutboxMessage` trong một transaction SQL; sau khi broker phục hồi, worker tự publish `tip.published` thành công. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 87. E2E-TIP-0087 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0087 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại (Dừng `rabbitmq` -> Member tạo Tip -> khởi động lại `rabbitmq`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Dừng `rabbitmq` -> Member tạo Tip -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Tip được lưu cùng `CatalogOutboxMessage` trong một transaction SQL; sau khi broker phục hồi, worker tự publish `tip.published` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 88. E2E-TIP-0088 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0088 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại (Dừng `rabbitmq` -> Member tạo Tip -> khởi động lại `rabbitmq`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Dừng `rabbitmq` -> Member tạo Tip -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Tip được lưu cùng `CatalogOutboxMessage` trong một transaction SQL; sau khi broker phục hồi, worker tự publish `tip.published` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 89. E2E-TIP-0089 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0089 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại (Dừng `rabbitmq` -> Member tạo Tip -> khởi động lại `rabbitmq`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Dừng `rabbitmq` -> Member tạo Tip -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Tip được lưu cùng `CatalogOutboxMessage` trong một transaction SQL; sau khi broker phục hồi, worker tự publish `tip.published` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 90. E2E-TIP-0090 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0090 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại [E2E-TIP-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi RabbitMQ tạm dừng lúc tạo Tip: API vẫn trả 201 và Outbox tự phát bù khi broker sống lại (Dừng `rabbitmq` -> Member tạo Tip -> khởi động lại `rabbitmq`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Dừng `rabbitmq` -> Member tạo Tip -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Tip được lưu cùng `CatalogOutboxMessage` trong một transaction SQL; sau khi broker phục hồi, worker tự publish `tip.published` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 91. E2E-TIP-0091 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0091 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường (Dừng `redis` -> tạo Tip và duyệt `/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Dừng `redis` -> tạo Tip và duyệt `/tips` |
| 8 | **Kết quả mong đợi** | `catalog-service` fallback êm ái sang SQL Server, hành trình người dùng hoàn tất 100%. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 92. E2E-TIP-0092 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0092 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường (Dừng `redis` -> tạo Tip và duyệt `/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Dừng `redis` -> tạo Tip và duyệt `/tips` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: `catalog-service` fallback êm ái sang SQL Server, hành trình người dùng hoàn tất 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 93. E2E-TIP-0093 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0093 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường (Dừng `redis` -> tạo Tip và duyệt `/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Dừng `redis` -> tạo Tip và duyệt `/tips` |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: `catalog-service` fallback êm ái sang SQL Server, hành trình người dùng hoàn tất 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 94. E2E-TIP-0094 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0094 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường (Dừng `redis` -> tạo Tip và duyệt `/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Dừng `redis` -> tạo Tip và duyệt `/tips` |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: `catalog-service` fallback êm ái sang SQL Server, hành trình người dùng hoàn tất 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 95. E2E-TIP-0095 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0095 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường [E2E-TIP-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi Redis tạm dừng lúc tạo/đọc Tip: không văng lỗi 500, đọc/ghi trực tiếp SQL bình thường (Dừng `redis` -> tạo Tip và duyệt `/tips`) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Dừng `redis` -> tạo Tip và duyệt `/tips` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: `catalog-service` fallback êm ái sang SQL Server, hành trình người dùng hoàn tất 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 96. E2E-TIP-0096 — Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0096 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)': Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy).<br>2. Thực hiện kịch bản: Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác (Member A có gói vừa chuyển sang Expired) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> CatalogDb -> Outbox)' (Chromium 1280x800; all services healthy); Member A có gói vừa chuyển sang Expired |
| 8 | **Kết quả mong đợi** | Quyền đọc mẹo Paid chung trên `/tips` bị khóa về 30% PREVIEW cho đến khi gia hạn thành công. Dữ liệu bảng Tips trên JamesThewCatalogDb, cache Redis và sự kiện Outbox khớp hoàn toàn với giao diện. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 97. E2E-TIP-0097 — Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0097 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR': Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000).<br>2. Thực hiện kịch bản: Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác (Member A có gói vừa chuyển sang Expired) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Kiểm chứng Ranh giới TipCreators (ADMIN,MEMBER vs CHEF/Guest) & Anti-IDOR' (Role matrix + ownership verification via Gateway :8000); Member A có gói vừa chuyển sang Expired |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác': chính sách TipCreators ('ADMIN,MEMBER', loại trừ CHEF) và kiểm tra chủ sở hữu AuthorId được thực thi nghiêm ngặt trên catalog-service, bảo đảm: Quyền đọc mẹo Paid chung trên `/tips` bị khóa về 30% PREVIEW cho đến khi gia hạn thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 98. E2E-TIP-0098 — Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0098 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms': Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle).<br>2. Thực hiện kịch bản: Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác (Member A có gói vừa chuyển sang Expired) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Cache Redis Lạnh (FLUSHDB) & Mạng Trễ 400ms' (FLUSHDB Redis trước thao tác + 400ms network throttle); Member A có gói vừa chuyển sang Expired |
| 8 | **Kết quả mong đợi** | Sau khi xóa trắng Redis và dưới độ trễ mạng 400ms, kịch bản 'Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác' không gặp race condition hay lỗi 500, hội tụ đúng kết quả: Quyền đọc mẹo Paid chung trên `/tips` bị khóa về 30% PREVIEW cho đến khi gia hạn thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 99. E2E-TIP-0099 — Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0099 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Tương tranh Gửi đúp & Phát lại Sự kiện tip.published] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published': Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery).<br>2. Thực hiện kịch bản: Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác (Member A có gói vừa chuyển sang Expired) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi đúp & Phát lại Sự kiện tip.published' (Double-submit guard + RabbitMQ at-least-once redelivery); Member A có gói vừa chuyển sang Expired |
| 8 | **Kết quả mong đợi** | Khi thao tác trong 'Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác' bị kích hoạt lặp hoặc RabbitMQ phát lại bản tin tip.published: không sinh bản ghi Tip hay thông báo trùng lặp, giữ vững: Quyền đọc mẹo Paid chung trên `/tips` bị khóa về 30% PREVIEW cho đến khi gia hạn thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |

### 100. E2E-TIP-0100 — Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | E2E-TIP-0100 |
| 3 | **Tên kiểm thử** | Hành trình Tip [Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS] — Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác [E2E-TIP-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E hành trình mẹo nấu ăn và quyền sở hữu ở nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS': Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check).<br>2. Thực hiện kịch bản: Member bị hết hạn gói hội viên vẫn xem được danh sách bài cũ của mình trên `/my-recipes` nhưng chỉ đọc được 30% mẹo Paid của người khác (Member A có gói vừa chuyển sang Expired) qua UI `/my-recipes`, `/chef`, `/admin`, `/tips` và Gateway :8000.<br>3. Kiểm tra HTTP response, SQL CatalogDb, Redis và RabbitMQ Outbox. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800 Modal UX, Tiếng Việt Có dấu & Chống XSS' (Mobile 360x800; Vietnamese Unicode + HTML/script escape check); Member A có gói vừa chuyển sang Expired |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800: thẻ mẹo và modal đọc chi tiết hiển thị rõ tiếng Việt có dấu, escape sạch mọi thẻ script/HTML độc hại và đảm bảo: Quyền đọc mẹo Paid chung trên `/tips` bị khóa về 30% PREVIEW cho đến khi gia hạn thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipesPage(initialTab='tips') & MyRecipesPage & AdminTipsTab -> Gateway -> catalog-service (/api/tips) -> AppConstants.RoleGroups.TipCreators -> RabbitMQ tip.published. |
