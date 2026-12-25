# E2E-COMMUNITY — Hành trình Feedback, Comment, Rating & Share xuyên `community-service` <-> `catalog-service` <-> `notification-service`

- **Service / Tầng tích hợp:** `12-e2e` — Hành trình End-to-End xuyên suốt `Frontend SPA + YARP API Gateway + 8 Microservices + SQL/Redis/RabbitMQ`
- **Chuỗi thành phần tham gia:** `RecipeDetailPage`, `FeedbackPage`, `AdminFeedbackTab` -> YARP Gateway (`Order: -2/-1` cho `/comments`, `/share`, `/shares`, `/share-counts`) -> `community-service:5008` -> RabbitMQ `feedback.submitted`/`deleted`/`recipe.shared` -> `CatalogSyncConsumerWorker`
- **Mã nguồn đối chiếu:** `gateway/appsettings.json`, `services/community/Services/CommunityApplicationService.cs`, `services/catalog/Services/CatalogEventProcessor.cs`, `frontend/src/services/api.js`
- **Fixture & Topo kiểm thử:** Đồng bộ tăng/giảm `FeedbackCount` & điểm sao trung bình khi gửi/xóa đánh giá, làm giàu `withCommunityShareCounts` và suy giảm êm ái (`Promise.allSettled` 5s) khi `community-service` bảo trì.
- **Tổng số test case:** **100** (`Critical`: 50 · `Major`: 45 · `Minor`: 5)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường Compose tích hợp.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `E2E-COMMUNITY-0001` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0001] | Critical | Untested |
| 2 | `E2E-COMMUNITY-0002` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0002] | Critical | Untested |
| 3 | `E2E-COMMUNITY-0003` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0003] | Critical | Untested |
| 4 | `E2E-COMMUNITY-0004` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0004] | Critical | Untested |
| 5 | `E2E-COMMUNITY-0005` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0005] | Critical | Untested |
| 6 | `E2E-COMMUNITY-0006` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0006] | Critical | Untested |
| 7 | `E2E-COMMUNITY-0007` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0007] | Critical | Untested |
| 8 | `E2E-COMMUNITY-0008` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0008] | Critical | Untested |
| 9 | `E2E-COMMUNITY-0009` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0009] | Critical | Untested |
| 10 | `E2E-COMMUNITY-0010` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0010] | Critical | Untested |
| 11 | `E2E-COMMUNITY-0011` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0011] | Major | Untested |
| 12 | `E2E-COMMUNITY-0012` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0012] | Major | Untested |
| 13 | `E2E-COMMUNITY-0013` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0013] | Major | Untested |
| 14 | `E2E-COMMUNITY-0014` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0014] | Major | Untested |
| 15 | `E2E-COMMUNITY-0015` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0015] | Major | Untested |
| 16 | `E2E-COMMUNITY-0016` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0016] | Critical | Untested |
| 17 | `E2E-COMMUNITY-0017` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0017] | Critical | Untested |
| 18 | `E2E-COMMUNITY-0018` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0018] | Critical | Untested |
| 19 | `E2E-COMMUNITY-0019` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0019] | Critical | Untested |
| 20 | `E2E-COMMUNITY-0020` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0020] | Critical | Untested |
| 21 | `E2E-COMMUNITY-0021` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0021] | Major | Untested |
| 22 | `E2E-COMMUNITY-0022` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0022] | Major | Untested |
| 23 | `E2E-COMMUNITY-0023` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0023] | Major | Untested |
| 24 | `E2E-COMMUNITY-0024` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0024] | Major | Untested |
| 25 | `E2E-COMMUNITY-0025` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0025] | Major | Untested |
| 26 | `E2E-COMMUNITY-0026` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0026] | Critical | Untested |
| 27 | `E2E-COMMUNITY-0027` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0027] | Critical | Untested |
| 28 | `E2E-COMMUNITY-0028` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0028] | Critical | Untested |
| 29 | `E2E-COMMUNITY-0029` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0029] | Critical | Untested |
| 30 | `E2E-COMMUNITY-0030` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0030] | Critical | Untested |
| 31 | `E2E-COMMUNITY-0031` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0031] | Major | Untested |
| 32 | `E2E-COMMUNITY-0032` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0032] | Major | Untested |
| 33 | `E2E-COMMUNITY-0033` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0033] | Major | Untested |
| 34 | `E2E-COMMUNITY-0034` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0034] | Major | Untested |
| 35 | `E2E-COMMUNITY-0035` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0035] | Major | Untested |
| 36 | `E2E-COMMUNITY-0036` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0036] | Major | Untested |
| 37 | `E2E-COMMUNITY-0037` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0037] | Major | Untested |
| 38 | `E2E-COMMUNITY-0038` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0038] | Major | Untested |
| 39 | `E2E-COMMUNITY-0039` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0039] | Major | Untested |
| 40 | `E2E-COMMUNITY-0040` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0040] | Major | Untested |
| 41 | `E2E-COMMUNITY-0041` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0041] | Major | Untested |
| 42 | `E2E-COMMUNITY-0042` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0042] | Major | Untested |
| 43 | `E2E-COMMUNITY-0043` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0043] | Major | Untested |
| 44 | `E2E-COMMUNITY-0044` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0044] | Major | Untested |
| 45 | `E2E-COMMUNITY-0045` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0045] | Major | Untested |
| 46 | `E2E-COMMUNITY-0046` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0046] | Critical | Untested |
| 47 | `E2E-COMMUNITY-0047` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0047] | Critical | Untested |
| 48 | `E2E-COMMUNITY-0048` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0048] | Critical | Untested |
| 49 | `E2E-COMMUNITY-0049` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0049] | Critical | Untested |
| 50 | `E2E-COMMUNITY-0050` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0050] | Critical | Untested |
| 51 | `E2E-COMMUNITY-0051` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0051] | Major | Untested |
| 52 | `E2E-COMMUNITY-0052` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0052] | Major | Untested |
| 53 | `E2E-COMMUNITY-0053` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0053] | Major | Untested |
| 54 | `E2E-COMMUNITY-0054` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0054] | Major | Untested |
| 55 | `E2E-COMMUNITY-0055` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0055] | Major | Untested |
| 56 | `E2E-COMMUNITY-0056` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0056] | Major | Untested |
| 57 | `E2E-COMMUNITY-0057` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0057] | Major | Untested |
| 58 | `E2E-COMMUNITY-0058` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0058] | Major | Untested |
| 59 | `E2E-COMMUNITY-0059` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0059] | Major | Untested |
| 60 | `E2E-COMMUNITY-0060` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0060] | Major | Untested |
| 61 | `E2E-COMMUNITY-0061` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0061] | Critical | Untested |
| 62 | `E2E-COMMUNITY-0062` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0062] | Critical | Untested |
| 63 | `E2E-COMMUNITY-0063` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0063] | Critical | Untested |
| 64 | `E2E-COMMUNITY-0064` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0064] | Critical | Untested |
| 65 | `E2E-COMMUNITY-0065` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0065] | Critical | Untested |
| 66 | `E2E-COMMUNITY-0066` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0066] | Major | Untested |
| 67 | `E2E-COMMUNITY-0067` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0067] | Major | Untested |
| 68 | `E2E-COMMUNITY-0068` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0068] | Major | Untested |
| 69 | `E2E-COMMUNITY-0069` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0069] | Major | Untested |
| 70 | `E2E-COMMUNITY-0070` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0070] | Major | Untested |
| 71 | `E2E-COMMUNITY-0071` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0071] | Critical | Untested |
| 72 | `E2E-COMMUNITY-0072` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0072] | Critical | Untested |
| 73 | `E2E-COMMUNITY-0073` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0073] | Critical | Untested |
| 74 | `E2E-COMMUNITY-0074` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0074] | Critical | Untested |
| 75 | `E2E-COMMUNITY-0075` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0075] | Critical | Untested |
| 76 | `E2E-COMMUNITY-0076` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0076] | Critical | Untested |
| 77 | `E2E-COMMUNITY-0077` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0077] | Critical | Untested |
| 78 | `E2E-COMMUNITY-0078` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0078] | Critical | Untested |
| 79 | `E2E-COMMUNITY-0079` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0079] | Critical | Untested |
| 80 | `E2E-COMMUNITY-0080` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0080] | Critical | Untested |
| 81 | `E2E-COMMUNITY-0081` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0081] | Critical | Untested |
| 82 | `E2E-COMMUNITY-0082` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0082] | Critical | Untested |
| 83 | `E2E-COMMUNITY-0083` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0083] | Critical | Untested |
| 84 | `E2E-COMMUNITY-0084` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0084] | Critical | Untested |
| 85 | `E2E-COMMUNITY-0085` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0085] | Critical | Untested |
| 86 | `E2E-COMMUNITY-0086` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0086] | Critical | Untested |
| 87 | `E2E-COMMUNITY-0087` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0087] | Critical | Untested |
| 88 | `E2E-COMMUNITY-0088` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0088] | Critical | Untested |
| 89 | `E2E-COMMUNITY-0089` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0089] | Critical | Untested |
| 90 | `E2E-COMMUNITY-0090` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0090] | Critical | Untested |
| 91 | `E2E-COMMUNITY-0091` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0091] | Minor | Untested |
| 92 | `E2E-COMMUNITY-0092` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0092] | Minor | Untested |
| 93 | `E2E-COMMUNITY-0093` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0093] | Minor | Untested |
| 94 | `E2E-COMMUNITY-0094` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0094] | Minor | Untested |
| 95 | `E2E-COMMUNITY-0095` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0095] | Minor | Untested |
| 96 | `E2E-COMMUNITY-0096` | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0096] | Major | Untested |
| 97 | `E2E-COMMUNITY-0097` | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0097] | Major | Untested |
| 98 | `E2E-COMMUNITY-0098` | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0098] | Major | Untested |
| 99 | `E2E-COMMUNITY-0099` | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0099] | Major | Untested |
| 100 | `E2E-COMMUNITY-0100` | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. E2E-COMMUNITY-0001 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0001 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! (Mở `/recipes` và `/recipes/501` thực hiện đọc bài + đọc bình luận + chia sẻ) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Mở `/recipes` và `/recipes/501` thực hiện đọc bài + đọc bình luận + chia sẻ |
| 8 | **Kết quả mong đợi** | 100% request đi đúng cluster mục tiêu, không bị route catch-all `/api/recipes/{**catch-all}` của Catalog nuốt nhầm! Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 2. E2E-COMMUNITY-0002 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0002 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! (Mở `/recipes` và `/recipes/501` thực hiện đọc bài + đọc bình luận + chia sẻ) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Mở `/recipes` và `/recipes/501` thực hiện đọc bài + đọc bình luận + chia sẻ |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`!': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: 100% request đi đúng cluster mục tiêu, không bị route catch-all `/api/recipes/{**catch-all}` của Catalog nuốt nhầm! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 3. E2E-COMMUNITY-0003 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0003 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! (Mở `/recipes` và `/recipes/501` thực hiện đọc bài + đọc bình luận + chia sẻ) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Mở `/recipes` và `/recipes/501` thực hiện đọc bài + đọc bình luận + chia sẻ |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`!': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: 100% request đi đúng cluster mục tiêu, không bị route catch-all `/api/recipes/{**catch-all}` của Catalog nuốt nhầm! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 4. E2E-COMMUNITY-0004 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0004 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! (Mở `/recipes` và `/recipes/501` thực hiện đọc bài + đọc bình luận + chia sẻ) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Mở `/recipes` và `/recipes/501` thực hiện đọc bài + đọc bình luận + chia sẻ |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`!': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: 100% request đi đúng cluster mục tiêu, không bị route catch-all `/api/recipes/{**catch-all}` của Catalog nuốt nhầm! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 5. E2E-COMMUNITY-0005 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0005 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! [E2E-COMMUNITY-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Định tuyến chính xác YARP Gateway trên cùng gốc `/api/recipes/*`: `/api/recipes/501` vào `catalog-cluster:5003`, trong khi `/comments`, `/share`, `/shares`, `/share-counts` (`Order: -1/-2`) vào `community-cluster:5008`! (Mở `/recipes` và `/recipes/501` thực hiện đọc bài + đọc bình luận + chia sẻ) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Mở `/recipes` và `/recipes/501` thực hiện đọc bài + đọc bình luận + chia sẻ |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: 100% request đi đúng cluster mục tiêu, không bị route catch-all `/api/recipes/{**catch-all}` của Catalog nuốt nhầm! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 6. E2E-COMMUNITY-0006 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0006 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` (Member Active đánh giá 5 sao trên `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Member Active đánh giá 5 sao trên `/recipes/501` |
| 8 | **Kết quả mong đợi** | `community-service` lưu feedback + phát Outbox `feedback.submitted`; `CatalogSyncConsumerWorker` cập nhật `FeedbackCount`/rating của recipe 501 và xóa Redis cache; `RecipeDetailPage` hiển thị ngay đánh giá mới. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 7. E2E-COMMUNITY-0007 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0007 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` (Member Active đánh giá 5 sao trên `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Member Active đánh giá 5 sao trên `/recipes/501` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service`': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: `community-service` lưu feedback + phát Outbox `feedback.submitted`; `CatalogSyncConsumerWorker` cập nhật `FeedbackCount`/rating của recipe 501 và xóa Redis cache; `RecipeDetailPage` hiển thị ngay đánh giá mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 8. E2E-COMMUNITY-0008 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0008 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` (Member Active đánh giá 5 sao trên `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Member Active đánh giá 5 sao trên `/recipes/501` |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service`': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: `community-service` lưu feedback + phát Outbox `feedback.submitted`; `CatalogSyncConsumerWorker` cập nhật `FeedbackCount`/rating của recipe 501 và xóa Redis cache; `RecipeDetailPage` hiển thị ngay đánh giá mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 9. E2E-COMMUNITY-0009 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0009 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` (Member Active đánh giá 5 sao trên `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Member Active đánh giá 5 sao trên `/recipes/501` |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service`': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: `community-service` lưu feedback + phát Outbox `feedback.submitted`; `CatalogSyncConsumerWorker` cập nhật `FeedbackCount`/rating của recipe 501 và xóa Redis cache; `RecipeDetailPage` hiển thị ngay đánh giá mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 10. E2E-COMMUNITY-0010 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0010 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` [E2E-COMMUNITY-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Member gửi đánh giá & bình luận cho công thức (`POST /api/feedbacks` kèm `recipeId=501`, `rating=5`, `comment`) -> đồng bộ `FeedbackCount` & Rating sang `catalog-service` (Member Active đánh giá 5 sao trên `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Member Active đánh giá 5 sao trên `/recipes/501` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: `community-service` lưu feedback + phát Outbox `feedback.submitted`; `CatalogSyncConsumerWorker` cập nhật `FeedbackCount`/rating của recipe 501 và xóa Redis cache; `RecipeDetailPage` hiển thị ngay đánh giá mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 11. E2E-COMMUNITY-0011 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0011 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) (Member B đánh giá công thức của Member A / Chef) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Member B đánh giá công thức của Member A / Chef |
| 8 | **Kết quả mong đợi** | `notification-service` tiêu thụ `feedback.submitted`, tạo thông báo cho tác giả bài viết và đẩy realtime qua `/hub/notifications`. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 12. E2E-COMMUNITY-0012 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0012 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) (Member B đánh giá công thức của Member A / Chef) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Member B đánh giá công thức của Member A / Chef |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`)': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: `notification-service` tiêu thụ `feedback.submitted`, tạo thông báo cho tác giả bài viết và đẩy realtime qua `/hub/notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 13. E2E-COMMUNITY-0013 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0013 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) (Member B đánh giá công thức của Member A / Chef) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Member B đánh giá công thức của Member A / Chef |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`)': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: `notification-service` tiêu thụ `feedback.submitted`, tạo thông báo cho tác giả bài viết và đẩy realtime qua `/hub/notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 14. E2E-COMMUNITY-0014 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0014 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) (Member B đánh giá công thức của Member A / Chef) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Member B đánh giá công thức của Member A / Chef |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`)': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: `notification-service` tiêu thụ `feedback.submitted`, tạo thông báo cho tác giả bài viết và đẩy realtime qua `/hub/notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 15. E2E-COMMUNITY-0015 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0015 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) [E2E-COMMUNITY-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Tác giả công thức (Member/Chef) nhận thông báo tự động trên `NotificationDropdown` khi có người gửi đánh giá (`ProcessFeedbackSubmittedAsync`) (Member B đánh giá công thức của Member A / Chef) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Member B đánh giá công thức của Member A / Chef |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: `notification-service` tiêu thụ `feedback.submitted`, tạo thông báo cho tác giả bài viết và đẩy realtime qua `/hub/notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 16. E2E-COMMUNITY-0016 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0016 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) (Guest điền form `/feedback` -> Submit) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Guest điền form `/feedback` -> Submit |
| 8 | **Kết quả mong đợi** | Lưu vào `JamesThewCommunityDb` với `RecipeId = null`; hiển thị trên `/admin?tab=feedback` ở bộ lọc `SITE`; không làm tăng nhầm `FeedbackCount` của bất kỳ công thức nào. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 17. E2E-COMMUNITY-0017 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0017 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) (Guest điền form `/feedback` -> Submit) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Guest điền form `/feedback` -> Submit |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`)': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: Lưu vào `JamesThewCommunityDb` với `RecipeId = null`; hiển thị trên `/admin?tab=feedback` ở bộ lọc `SITE`; không làm tăng nhầm `FeedbackCount` của bất kỳ công thức nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 18. E2E-COMMUNITY-0018 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0018 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) (Guest điền form `/feedback` -> Submit) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Guest điền form `/feedback` -> Submit |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`)': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: Lưu vào `JamesThewCommunityDb` với `RecipeId = null`; hiển thị trên `/admin?tab=feedback` ở bộ lọc `SITE`; không làm tăng nhầm `FeedbackCount` của bất kỳ công thức nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 19. E2E-COMMUNITY-0019 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0019 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) (Guest điền form `/feedback` -> Submit) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Guest điền form `/feedback` -> Submit |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`)': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: Lưu vào `JamesThewCommunityDb` với `RecipeId = null`; hiển thị trên `/admin?tab=feedback` ở bộ lọc `SITE`; không làm tăng nhầm `FeedbackCount` của bất kỳ công thức nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 20. E2E-COMMUNITY-0020 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0020 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) [E2E-COMMUNITY-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Guest gửi góp ý chung cho nền tảng trên `/feedback` (`POST /api/feedbacks` với `recipeId=null`, `senderName`, `senderEmail`, `comment`) (Guest điền form `/feedback` -> Submit) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Guest điền form `/feedback` -> Submit |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: Lưu vào `JamesThewCommunityDb` với `RecipeId = null`; hiển thị trên `/admin?tab=feedback` ở bộ lọc `SITE`; không làm tăng nhầm `FeedbackCount` của bất kỳ công thức nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 21. E2E-COMMUNITY-0021 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0021 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực (Member Active mở `/feedback` -> chỉ nhập `comment` -> Submit) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Member Active mở `/feedback` -> chỉ nhập `comment` -> Submit |
| 8 | **Kết quả mong đợi** | Form ẩn ô Name/Email, gửi thành công về `community-service` và xuất hiện đúng trong bảng quản trị Admin. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 22. E2E-COMMUNITY-0022 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0022 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực (Member Active mở `/feedback` -> chỉ nhập `comment` -> Submit) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Member Active mở `/feedback` -> chỉ nhập `comment` -> Submit |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: Form ẩn ô Name/Email, gửi thành công về `community-service` và xuất hiện đúng trong bảng quản trị Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 23. E2E-COMMUNITY-0023 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0023 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực (Member Active mở `/feedback` -> chỉ nhập `comment` -> Submit) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Member Active mở `/feedback` -> chỉ nhập `comment` -> Submit |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: Form ẩn ô Name/Email, gửi thành công về `community-service` và xuất hiện đúng trong bảng quản trị Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 24. E2E-COMMUNITY-0024 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0024 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực (Member Active mở `/feedback` -> chỉ nhập `comment` -> Submit) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Member Active mở `/feedback` -> chỉ nhập `comment` -> Submit |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: Form ẩn ô Name/Email, gửi thành công về `community-service` và xuất hiện đúng trong bảng quản trị Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 25. E2E-COMMUNITY-0025 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0025 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực [E2E-COMMUNITY-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Member đã đăng nhập gửi góp ý trên `/feedback`: tự động gắn tên & email từ tài khoản xác thực (Member Active mở `/feedback` -> chỉ nhập `comment` -> Submit) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Member Active mở `/feedback` -> chỉ nhập `comment` -> Submit |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: Form ẩn ô Name/Email, gửi thành công về `community-service` và xuất hiện đúng trong bảng quản trị Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 26. E2E-COMMUNITY-0026 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0026 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! (Xóa 1 đánh giá 1 sao của `recipeId=501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Xóa 1 đánh giá 1 sao của `recipeId=501` |
| 8 | **Kết quả mong đợi** | `community-service` xóa bản ghi + ghi Outbox `feedback.deleted`; `CatalogEventProcessor` giảm `FeedbackCount` đi 1, cập nhật lại trung bình sao và làm mới Redis cache. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 27. E2E-COMMUNITY-0027 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0027 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! (Xóa 1 đánh giá 1 sao của `recipeId=501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Xóa 1 đánh giá 1 sao của `recipeId=501` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating!': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: `community-service` xóa bản ghi + ghi Outbox `feedback.deleted`; `CatalogEventProcessor` giảm `FeedbackCount` đi 1, cập nhật lại trung bình sao và làm mới Redis cache. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 28. E2E-COMMUNITY-0028 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0028 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! (Xóa 1 đánh giá 1 sao của `recipeId=501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Xóa 1 đánh giá 1 sao của `recipeId=501` |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating!': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: `community-service` xóa bản ghi + ghi Outbox `feedback.deleted`; `CatalogEventProcessor` giảm `FeedbackCount` đi 1, cập nhật lại trung bình sao và làm mới Redis cache. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 29. E2E-COMMUNITY-0029 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0029 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! (Xóa 1 đánh giá 1 sao của `recipeId=501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Xóa 1 đánh giá 1 sao của `recipeId=501` |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating!': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: `community-service` xóa bản ghi + ghi Outbox `feedback.deleted`; `CatalogEventProcessor` giảm `FeedbackCount` đi 1, cập nhật lại trung bình sao và làm mới Redis cache. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 30. E2E-COMMUNITY-0030 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0030 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! [E2E-COMMUNITY-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Admin xóa feedback vi phạm trên `/admin?tab=feedback` (`DELETE /api/feedbacks/{id}`) -> phát `feedback.deleted` -> `catalog-service` giảm `FeedbackCount` và tính lại Rating! (Xóa 1 đánh giá 1 sao của `recipeId=501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Xóa 1 đánh giá 1 sao của `recipeId=501` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: `community-service` xóa bản ghi + ghi Outbox `feedback.deleted`; `CatalogEventProcessor` giảm `FeedbackCount` đi 1, cập nhật lại trung bình sao và làm mới Redis cache. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 31. E2E-COMMUNITY-0031 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0031 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) (GET & POST `/api/recipes/501/comments`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); GET & POST `/api/recipes/501/comments` |
| 8 | **Kết quả mong đợi** | Lưu và phân trang/hiển thị đúng thứ tự bình luận của riêng `recipeId=501`, không lẫn bình luận của `recipeId=502`. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 32. E2E-COMMUNITY-0032 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0032 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) (GET & POST `/api/recipes/501/comments`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); GET & POST `/api/recipes/501/comments` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`)': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: Lưu và phân trang/hiển thị đúng thứ tự bình luận của riêng `recipeId=501`, không lẫn bình luận của `recipeId=502`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 33. E2E-COMMUNITY-0033 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0033 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) (GET & POST `/api/recipes/501/comments`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); GET & POST `/api/recipes/501/comments` |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`)': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: Lưu và phân trang/hiển thị đúng thứ tự bình luận của riêng `recipeId=501`, không lẫn bình luận của `recipeId=502`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 34. E2E-COMMUNITY-0034 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0034 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) (GET & POST `/api/recipes/501/comments`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); GET & POST `/api/recipes/501/comments` |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`)': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: Lưu và phân trang/hiển thị đúng thứ tự bình luận của riêng `recipeId=501`, không lẫn bình luận của `recipeId=502`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 35. E2E-COMMUNITY-0035 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0035 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) [E2E-COMMUNITY-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Đăng và đọc danh sách bình luận theo công thức qua endpoint chuyên biệt `/api/recipes/{recipeId}/comments` (và `/api/v1/recipes/{recipeId}/comments`) (GET & POST `/api/recipes/501/comments`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); GET & POST `/api/recipes/501/comments` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: Lưu và phân trang/hiển thị đúng thứ tự bình luận của riêng `recipeId=501`, không lẫn bình luận của `recipeId=502`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 36. E2E-COMMUNITY-0036 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0036 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) (Click Copy Link & Share Facebook trên `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Click Copy Link & Share Facebook trên `/recipes/501` |
| 8 | **Kết quả mong đợi** | `community-service` tăng bộ đếm share, phát Outbox `recipe.shared`, trả tổng lượt chia sẻ mới và UI cập nhật `shareCount` tức thì. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 37. E2E-COMMUNITY-0037 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0037 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) (Click Copy Link & Share Facebook trên `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Click Copy Link & Share Facebook trên `/recipes/501` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`)': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: `community-service` tăng bộ đếm share, phát Outbox `recipe.shared`, trả tổng lượt chia sẻ mới và UI cập nhật `shareCount` tức thì. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 38. E2E-COMMUNITY-0038 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0038 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) (Click Copy Link & Share Facebook trên `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Click Copy Link & Share Facebook trên `/recipes/501` |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`)': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: `community-service` tăng bộ đếm share, phát Outbox `recipe.shared`, trả tổng lượt chia sẻ mới và UI cập nhật `shareCount` tức thì. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 39. E2E-COMMUNITY-0039 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0039 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) (Click Copy Link & Share Facebook trên `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Click Copy Link & Share Facebook trên `/recipes/501` |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`)': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: `community-service` tăng bộ đếm share, phát Outbox `recipe.shared`, trả tổng lượt chia sẻ mới và UI cập nhật `shareCount` tức thì. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 40. E2E-COMMUNITY-0040 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0040 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) [E2E-COMMUNITY-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Chia sẻ công thức qua nút Copy Link (`channel='link'`) và Facebook (`channel='facebook'`) trên `RecipeDetailPage` (`POST /api/recipes/501/share`) (Click Copy Link & Share Facebook trên `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Click Copy Link & Share Facebook trên `/recipes/501` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: `community-service` tăng bộ đếm share, phát Outbox `recipe.shared`, trả tổng lượt chia sẻ mới và UI cập nhật `shareCount` tức thì. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 41. E2E-COMMUNITY-0041 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0041 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) (Mở `/recipes` có 12 công thức sau khi vừa share bài 501 lên 5 lần) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Mở `/recipes` có 12 công thức sau khi vừa share bài 501 lên 5 lần |
| 8 | **Kết quả mong đợi** | `api.js` tự gọi `/api/recipes/share-counts` và trộn `shareCount=5` vào thẻ công thức 501 trên danh sách. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 42. E2E-COMMUNITY-0042 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0042 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) (Mở `/recipes` có 12 công thức sau khi vừa share bài 501 lên 5 lần) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Mở `/recipes` có 12 công thức sau khi vừa share bài 501 lên 5 lần |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`)': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: `api.js` tự gọi `/api/recipes/share-counts` và trộn `shareCount=5` vào thẻ công thức 501 trên danh sách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 43. E2E-COMMUNITY-0043 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0043 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) (Mở `/recipes` có 12 công thức sau khi vừa share bài 501 lên 5 lần) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Mở `/recipes` có 12 công thức sau khi vừa share bài 501 lên 5 lần |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`)': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: `api.js` tự gọi `/api/recipes/share-counts` và trộn `shareCount=5` vào thẻ công thức 501 trên danh sách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 44. E2E-COMMUNITY-0044 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0044 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) (Mở `/recipes` có 12 công thức sau khi vừa share bài 501 lên 5 lần) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Mở `/recipes` có 12 công thức sau khi vừa share bài 501 lên 5 lần |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`)': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: `api.js` tự gọi `/api/recipes/share-counts` và trộn `shareCount=5` vào thẻ công thức 501 trên danh sách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 45. E2E-COMMUNITY-0045 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0045 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) [E2E-COMMUNITY-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Làm giàu hàng loạt số lượt chia sẻ trên danh sách `/recipes` qua `withCommunityShareCounts` (`GET /api/recipes/share-counts?ids=501,502,...`) (Mở `/recipes` có 12 công thức sau khi vừa share bài 501 lên 5 lần) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Mở `/recipes` có 12 công thức sau khi vừa share bài 501 lên 5 lần |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: `api.js` tự gọi `/api/recipes/share-counts` và trộn `shareCount=5` vào thẻ công thức 501 trên danh sách. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 46. E2E-COMMUNITY-0046 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0046 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! (Dừng container `community-service` -> mở `/recipes` và `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Dừng container `community-service` -> mở `/recipes` và `/recipes/501` |
| 8 | **Kết quả mong đợi** | `withCommunityShareCounts` dùng `Promise.allSettled` với `timeout: 5000` và `RecipeDetailPage` `.catch(() => {})` trên `feedbackApi.getByRecipe` -> thư viện công thức từ `catalog-service` vẫn hoạt động mượt 100%! Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 47. E2E-COMMUNITY-0047 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0047 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! (Dừng container `community-service` -> mở `/recipes` và `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Dừng container `community-service` -> mở `/recipes` và `/recipes/501` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức!': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: `withCommunityShareCounts` dùng `Promise.allSettled` với `timeout: 5000` và `RecipeDetailPage` `.catch(() => {})` trên `feedbackApi.getByRecipe` -> thư viện công thức từ `catalog-service` vẫn hoạt động mượt 100%! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 48. E2E-COMMUNITY-0048 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0048 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! (Dừng container `community-service` -> mở `/recipes` và `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Dừng container `community-service` -> mở `/recipes` và `/recipes/501` |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức!': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: `withCommunityShareCounts` dùng `Promise.allSettled` với `timeout: 5000` và `RecipeDetailPage` `.catch(() => {})` trên `feedbackApi.getByRecipe` -> thư viện công thức từ `catalog-service` vẫn hoạt động mượt 100%! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 49. E2E-COMMUNITY-0049 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0049 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! (Dừng container `community-service` -> mở `/recipes` và `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Dừng container `community-service` -> mở `/recipes` và `/recipes/501` |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức!': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: `withCommunityShareCounts` dùng `Promise.allSettled` với `timeout: 5000` và `RecipeDetailPage` `.catch(() => {})` trên `feedbackApi.getByRecipe` -> thư viện công thức từ `catalog-service` vẫn hoạt động mượt 100%! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 50. E2E-COMMUNITY-0050 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0050 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! [E2E-COMMUNITY-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Suy giảm êm ái (Graceful Degradation) khi `community-service:5008` bị sập hoặc quá tải > 5000ms: trang `/recipes` và `/recipes/501` VẪN hiển thị đầy đủ công thức! (Dừng container `community-service` -> mở `/recipes` và `/recipes/501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Dừng container `community-service` -> mở `/recipes` và `/recipes/501` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: `withCommunityShareCounts` dùng `Promise.allSettled` với `timeout: 5000` và `RecipeDetailPage` `.catch(() => {})` trên `feedbackApi.getByRecipe` -> thư viện công thức từ `catalog-service` vẫn hoạt động mượt 100%! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 51. E2E-COMMUNITY-0051 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0051 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback (Thêm 3 đánh giá (5, 4, 3 sao) -> Xóa đánh giá 3 sao) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Thêm 3 đánh giá (5, 4, 3 sao) -> Xóa đánh giá 3 sao |
| 8 | **Kết quả mong đợi** | Trung bình chuyển từ `4.0` (3 lượt) thành `4.5` (2 lượt) đồng nhất trên cả `community-service` và `catalog-service`. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 52. E2E-COMMUNITY-0052 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0052 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback (Thêm 3 đánh giá (5, 4, 3 sao) -> Xóa đánh giá 3 sao) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Thêm 3 đánh giá (5, 4, 3 sao) -> Xóa đánh giá 3 sao |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: Trung bình chuyển từ `4.0` (3 lượt) thành `4.5` (2 lượt) đồng nhất trên cả `community-service` và `catalog-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 53. E2E-COMMUNITY-0053 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0053 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback (Thêm 3 đánh giá (5, 4, 3 sao) -> Xóa đánh giá 3 sao) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Thêm 3 đánh giá (5, 4, 3 sao) -> Xóa đánh giá 3 sao |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: Trung bình chuyển từ `4.0` (3 lượt) thành `4.5` (2 lượt) đồng nhất trên cả `community-service` và `catalog-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 54. E2E-COMMUNITY-0054 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0054 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback (Thêm 3 đánh giá (5, 4, 3 sao) -> Xóa đánh giá 3 sao) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Thêm 3 đánh giá (5, 4, 3 sao) -> Xóa đánh giá 3 sao |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: Trung bình chuyển từ `4.0` (3 lượt) thành `4.5` (2 lượt) đồng nhất trên cả `community-service` và `catalog-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 55. E2E-COMMUNITY-0055 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0055 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback [E2E-COMMUNITY-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Tổng hợp điểm đánh giá (Rating Summary: trung bình sao, tổng lượt đánh giá, phân bố 1–5 sao) tính toán chính xác sau chuỗi Thêm + Xóa feedback (Thêm 3 đánh giá (5, 4, 3 sao) -> Xóa đánh giá 3 sao) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Thêm 3 đánh giá (5, 4, 3 sao) -> Xóa đánh giá 3 sao |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: Trung bình chuyển từ `4.0` (3 lượt) thành `4.5` (2 lượt) đồng nhất trên cả `community-service` và `catalog-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 56. E2E-COMMUNITY-0056 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0056 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài (Gửi `rating=6` hoặc `comment='   '` qua Gateway) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Gửi `rating=6` hoặc `comment='   '` qua Gateway |
| 8 | **Kết quả mong đợi** | `community-service` từ chối `400 Bad Request`; không lưu dữ liệu làm lệch trung bình sao. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 57. E2E-COMMUNITY-0057 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0057 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài (Gửi `rating=6` hoặc `comment='   '` qua Gateway) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Gửi `rating=6` hoặc `comment='   '` qua Gateway |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: `community-service` từ chối `400 Bad Request`; không lưu dữ liệu làm lệch trung bình sao. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 58. E2E-COMMUNITY-0058 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0058 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài (Gửi `rating=6` hoặc `comment='   '` qua Gateway) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Gửi `rating=6` hoặc `comment='   '` qua Gateway |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: `community-service` từ chối `400 Bad Request`; không lưu dữ liệu làm lệch trung bình sao. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 59. E2E-COMMUNITY-0059 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0059 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài (Gửi `rating=6` hoặc `comment='   '` qua Gateway) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Gửi `rating=6` hoặc `comment='   '` qua Gateway |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: `community-service` từ chối `400 Bad Request`; không lưu dữ liệu làm lệch trung bình sao. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 60. E2E-COMMUNITY-0060 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0060 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài [E2E-COMMUNITY-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Validation biên giá trị `rating` (ngoài khoảng `1..5`, ví dụ `0`, `6`, `-1`) và `comment` rỗng/quá dài (Gửi `rating=6` hoặc `comment='   '` qua Gateway) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Gửi `rating=6` hoặc `comment='   '` qua Gateway |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: `community-service` từ chối `400 Bad Request`; không lưu dữ liệu làm lệch trung bình sao. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 61. E2E-COMMUNITY-0061 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0061 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) (Member thử xóa feedback của người khác qua Gateway) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Member thử xóa feedback của người khác qua Gateway |
| 8 | **Kết quả mong đợi** | Nhận `401` hoặc `403 Forbidden`; dữ liệu đánh giá giữ nguyên. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 62. E2E-COMMUNITY-0062 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0062 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) (Member thử xóa feedback của người khác qua Gateway) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Member thử xóa feedback của người khác qua Gateway |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt)': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: Nhận `401` hoặc `403 Forbidden`; dữ liệu đánh giá giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 63. E2E-COMMUNITY-0063 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0063 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) (Member thử xóa feedback của người khác qua Gateway) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Member thử xóa feedback của người khác qua Gateway |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt)': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: Nhận `401` hoặc `403 Forbidden`; dữ liệu đánh giá giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 64. E2E-COMMUNITY-0064 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0064 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) (Member thử xóa feedback của người khác qua Gateway) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Member thử xóa feedback của người khác qua Gateway |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt)': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: Nhận `401` hoặc `403 Forbidden`; dữ liệu đánh giá giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 65. E2E-COMMUNITY-0065 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0065 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) [E2E-COMMUNITY-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Phân quyền xóa feedback: Guest, MEMBER và CHEF gọi `DELETE /api/feedbacks/{id}` đều bị từ chối `401/403` (chỉ ADMIN được xóa kiểm duyệt) (Member thử xóa feedback của người khác qua Gateway) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Member thử xóa feedback của người khác qua Gateway |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: Nhận `401` hoặc `403 Forbidden`; dữ liệu đánh giá giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 66. E2E-COMMUNITY-0066 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0066 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` (25 feedbacks (15 recipe, 10 site)) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); 25 feedbacks (15 recipe, 10 site) |
| 8 | **Kết quả mong đợi** | Phân trang chuẩn xác, số đếm `recipeFeedback` và `siteFeedback` trên Admin Overview khớp tuyệt đối với bảng chi tiết. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 67. E2E-COMMUNITY-0067 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0067 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` (25 feedbacks (15 recipe, 10 site)) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); 25 feedbacks (15 recipe, 10 site) |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE`': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: Phân trang chuẩn xác, số đếm `recipeFeedback` và `siteFeedback` trên Admin Overview khớp tuyệt đối với bảng chi tiết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 68. E2E-COMMUNITY-0068 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0068 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` (25 feedbacks (15 recipe, 10 site)) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); 25 feedbacks (15 recipe, 10 site) |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE`': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: Phân trang chuẩn xác, số đếm `recipeFeedback` và `siteFeedback` trên Admin Overview khớp tuyệt đối với bảng chi tiết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 69. E2E-COMMUNITY-0069 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0069 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` (25 feedbacks (15 recipe, 10 site)) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); 25 feedbacks (15 recipe, 10 site) |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE`': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: Phân trang chuẩn xác, số đếm `recipeFeedback` và `siteFeedback` trên Admin Overview khớp tuyệt đối với bảng chi tiết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 70. E2E-COMMUNITY-0070 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0070 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` [E2E-COMMUNITY-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Lọc và phân trang bảng kiểm duyệt Feedback của Admin (`GET /api/feedbacks/paged?page=1&pageSize=10`) giữa `ALL`, `RECIPE` và `SITE` (25 feedbacks (15 recipe, 10 site)) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); 25 feedbacks (15 recipe, 10 site) |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: Phân trang chuẩn xác, số đếm `recipeFeedback` và `siteFeedback` trên Admin Overview khớp tuyệt đối với bảng chi tiết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 71. E2E-COMMUNITY-0071 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0071 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá (Dừng `rabbitmq` -> gửi 2 feedback & xóa 1 feedback -> khởi động lại `rabbitmq`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Dừng `rabbitmq` -> gửi 2 feedback & xóa 1 feedback -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | `CommunityOutboxPublisher` giữ đầy đủ thứ tự sự kiện và đồng bộ chính xác `FeedbackCount` sang `catalog-service` sau khi broker sống lại. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 72. E2E-COMMUNITY-0072 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0072 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá (Dừng `rabbitmq` -> gửi 2 feedback & xóa 1 feedback -> khởi động lại `rabbitmq`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Dừng `rabbitmq` -> gửi 2 feedback & xóa 1 feedback -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: `CommunityOutboxPublisher` giữ đầy đủ thứ tự sự kiện và đồng bộ chính xác `FeedbackCount` sang `catalog-service` sau khi broker sống lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 73. E2E-COMMUNITY-0073 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0073 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá (Dừng `rabbitmq` -> gửi 2 feedback & xóa 1 feedback -> khởi động lại `rabbitmq`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Dừng `rabbitmq` -> gửi 2 feedback & xóa 1 feedback -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: `CommunityOutboxPublisher` giữ đầy đủ thứ tự sự kiện và đồng bộ chính xác `FeedbackCount` sang `catalog-service` sau khi broker sống lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 74. E2E-COMMUNITY-0074 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0074 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá (Dừng `rabbitmq` -> gửi 2 feedback & xóa 1 feedback -> khởi động lại `rabbitmq`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Dừng `rabbitmq` -> gửi 2 feedback & xóa 1 feedback -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: `CommunityOutboxPublisher` giữ đầy đủ thứ tự sự kiện và đồng bộ chính xác `FeedbackCount` sang `catalog-service` sau khi broker sống lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 75. E2E-COMMUNITY-0075 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0075 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá [E2E-COMMUNITY-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Khôi phục bất đồng bộ khi RabbitMQ tạm dừng lúc người dùng gửi/xóa đánh giá (Dừng `rabbitmq` -> gửi 2 feedback & xóa 1 feedback -> khởi động lại `rabbitmq`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Dừng `rabbitmq` -> gửi 2 feedback & xóa 1 feedback -> khởi động lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: `CommunityOutboxPublisher` giữ đầy đủ thứ tự sự kiện và đồng bộ chính xác `FeedbackCount` sang `catalog-service` sau khi broker sống lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 76. E2E-COMMUNITY-0076 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0076 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin (Replay cùng `MessageId` vào `jamesthew.catalog.sync.queue`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Replay cùng `MessageId` vào `jamesthew.catalog.sync.queue` |
| 8 | **Kết quả mong đợi** | `FeedbackCount` chỉ cộng/trừ ĐÚNG 1 lần duy nhất, không bị lệch âm hay cộng đúp. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 77. E2E-COMMUNITY-0077 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0077 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin (Replay cùng `MessageId` vào `jamesthew.catalog.sync.queue`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Replay cùng `MessageId` vào `jamesthew.catalog.sync.queue` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: `FeedbackCount` chỉ cộng/trừ ĐÚNG 1 lần duy nhất, không bị lệch âm hay cộng đúp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 78. E2E-COMMUNITY-0078 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0078 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin (Replay cùng `MessageId` vào `jamesthew.catalog.sync.queue`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Replay cùng `MessageId` vào `jamesthew.catalog.sync.queue` |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: `FeedbackCount` chỉ cộng/trừ ĐÚNG 1 lần duy nhất, không bị lệch âm hay cộng đúp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 79. E2E-COMMUNITY-0079 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0079 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin (Replay cùng `MessageId` vào `jamesthew.catalog.sync.queue`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Replay cùng `MessageId` vào `jamesthew.catalog.sync.queue` |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: `FeedbackCount` chỉ cộng/trừ ĐÚNG 1 lần duy nhất, không bị lệch âm hay cộng đúp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 80. E2E-COMMUNITY-0080 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0080 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin [E2E-COMMUNITY-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Khử trùng lặp sự kiện `feedback.submitted` / `feedback.deleted` trên `CatalogEventProcessor` khi RabbitMQ giao lại bản tin (Replay cùng `MessageId` vào `jamesthew.catalog.sync.queue`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Replay cùng `MessageId` vào `jamesthew.catalog.sync.queue` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: `FeedbackCount` chỉ cộng/trừ ĐÚNG 1 lần duy nhất, không bị lệch âm hay cộng đúp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 81. E2E-COMMUNITY-0081 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0081 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` (comment='<svg onload=alert(1)> Món ăn tuyệt hảo!') trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); comment='<svg onload=alert(1)> Món ăn tuyệt hảo!' |
| 8 | **Kết quả mong đợi** | Không thực thi mã độc trên cả màn hình người đọc công khai lẫn màn hình kiểm duyệt của Admin. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 82. E2E-COMMUNITY-0082 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0082 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` (comment='<svg onload=alert(1)> Món ăn tuyệt hảo!') trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); comment='<svg onload=alert(1)> Món ăn tuyệt hảo!' |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab`': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: Không thực thi mã độc trên cả màn hình người đọc công khai lẫn màn hình kiểm duyệt của Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 83. E2E-COMMUNITY-0083 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0083 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` (comment='<svg onload=alert(1)> Món ăn tuyệt hảo!') trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); comment='<svg onload=alert(1)> Món ăn tuyệt hảo!' |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab`': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: Không thực thi mã độc trên cả màn hình người đọc công khai lẫn màn hình kiểm duyệt của Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 84. E2E-COMMUNITY-0084 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0084 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` (comment='<svg onload=alert(1)> Món ăn tuyệt hảo!') trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); comment='<svg onload=alert(1)> Món ăn tuyệt hảo!' |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab`': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: Không thực thi mã độc trên cả màn hình người đọc công khai lẫn màn hình kiểm duyệt của Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 85. E2E-COMMUNITY-0085 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0085 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` [E2E-COMMUNITY-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Bảo vệ XSS xuyên suốt từ form Feedback/Comment -> `CommunityDbContext` -> `RecipeFeedbackSection` & `AdminFeedbackTab` (comment='<svg onload=alert(1)> Món ăn tuyệt hảo!') trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); comment='<svg onload=alert(1)> Món ăn tuyệt hảo!' |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: Không thực thi mã độc trên cả màn hình người đọc công khai lẫn màn hình kiểm duyệt của Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 86. E2E-COMMUNITY-0086 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0086 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest (Kiểm tra JSON trả về của `GET /api/feedbacks/recipe/501` cho Guest) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Kiểm tra JSON trả về của `GET /api/feedbacks/recipe/501` cho Guest |
| 8 | **Kết quả mong đợi** | Không phơi bày địa chỉ email cá nhân của các thành viên khác ra ngoài công cộng. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 87. E2E-COMMUNITY-0087 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0087 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest (Kiểm tra JSON trả về của `GET /api/feedbacks/recipe/501` cho Guest) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Kiểm tra JSON trả về của `GET /api/feedbacks/recipe/501` cho Guest |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: Không phơi bày địa chỉ email cá nhân của các thành viên khác ra ngoài công cộng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 88. E2E-COMMUNITY-0088 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0088 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest (Kiểm tra JSON trả về của `GET /api/feedbacks/recipe/501` cho Guest) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Kiểm tra JSON trả về của `GET /api/feedbacks/recipe/501` cho Guest |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: Không phơi bày địa chỉ email cá nhân của các thành viên khác ra ngoài công cộng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 89. E2E-COMMUNITY-0089 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0089 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest (Kiểm tra JSON trả về của `GET /api/feedbacks/recipe/501` cho Guest) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Kiểm tra JSON trả về của `GET /api/feedbacks/recipe/501` cho Guest |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: Không phơi bày địa chỉ email cá nhân của các thành viên khác ra ngoài công cộng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 90. E2E-COMMUNITY-0090 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0090 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest [E2E-COMMUNITY-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Bảo vệ quyền riêng tư (PII Scrubbing): Email người gửi góp ý (`senderEmail`) hiển thị cho Admin kiểm duyệt nhưng KHÔNG lộ công khai trên API bình luận công thức cho Guest (Kiểm tra JSON trả về của `GET /api/feedbacks/recipe/501` cho Guest) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Kiểm tra JSON trả về của `GET /api/feedbacks/recipe/501` cho Guest |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: Không phơi bày địa chỉ email cá nhân của các thành viên khác ra ngoài công cộng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 91. E2E-COMMUNITY-0091 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0091 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP (Gọi `POST /api/recipes/abc/share`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Gọi `POST /api/recipes/abc/share` |
| 8 | **Kết quả mong đợi** | Ràng buộc route `{recipeId:int}` xử lý sạch (400/404), không làm crash Gateway hay downstream service. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 92. E2E-COMMUNITY-0092 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0092 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP (Gọi `POST /api/recipes/abc/share`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Gọi `POST /api/recipes/abc/share` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: Ràng buộc route `{recipeId:int}` xử lý sạch (400/404), không làm crash Gateway hay downstream service. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 93. E2E-COMMUNITY-0093 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0093 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP (Gọi `POST /api/recipes/abc/share`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Gọi `POST /api/recipes/abc/share` |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: Ràng buộc route `{recipeId:int}` xử lý sạch (400/404), không làm crash Gateway hay downstream service. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 94. E2E-COMMUNITY-0094 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0094 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP (Gọi `POST /api/recipes/abc/share`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Gọi `POST /api/recipes/abc/share` |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: Ràng buộc route `{recipeId:int}` xử lý sạch (400/404), không làm crash Gateway hay downstream service. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 95. E2E-COMMUNITY-0095 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0095 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP [E2E-COMMUNITY-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Chia sẻ công thức với `recipeId` không phải số nguyên trên URL (`/api/recipes/not-an-int/share`) xử lý đúng ràng buộc `{recipeId:int}` của YARP (Gọi `POST /api/recipes/abc/share`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Gọi `POST /api/recipes/abc/share` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: Ràng buộc route `{recipeId:int}` xử lý sạch (400/404), không làm crash Gateway hay downstream service. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 96. E2E-COMMUNITY-0096 — Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0096 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)': Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace).<br>2. Thực hiện kịch bản: Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) (Concurrent shares + feedbacks trên `recipeId=501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway Order -2/-1 -> CommunityDb -> Catalog/Notif Sync)' (Chromium 1280x800; YARP route override + Outbox projection trace); Concurrent shares + feedbacks trên `recipeId=501` |
| 8 | **Kết quả mong đợi** | Tổng `shareCount` tăng đủ +15 và `FeedbackCount` tăng đủ +10 sau khi hội tụ. Định tuyến YARP ưu tiên (Order -2/-1) và đồng bộ bất đồng bộ sang CatalogDb/Redis/NotificationDb khớp tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 97. E2E-COMMUNITY-0097 — Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0097 |
| 3 | **Tên kiểm thử** | Hành trình Community [Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi': Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit).<br>2. Thực hiện kịch bản: Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) (Concurrent shares + feedbacks trên `recipeId=501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Phân quyền Kiểm duyệt & Bảo vệ PII Email Người gửi' (Authz boundary (Guest/Member vs Admin delete) + public JSON PII audit); Concurrent shares + feedbacks trên `recipeId=501` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention)': quyền xóa kiểm duyệt khóa chặt cho riêng ADMIN và API bình luận công khai không bao giờ phơi bày email cá nhân người gửi, đồng thời đảm bảo: Tổng `shareCount` tăng đủ +15 và `FeedbackCount` tăng đủ +10 sau khi hội tụ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 98. E2E-COMMUNITY-0098 — Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0098 |
| 3 | **Tên kiểm thử** | Hành trình Community [Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)': Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check).<br>2. Thực hiện kịch bản: Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) (Concurrent shares + feedbacks trên `recipeId=501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi & Suy giảm Êm ái (Redis Lạnh / Broker Trễ / Timeout 5000ms)' (FLUSHDB Redis + 400ms latency / fault isolation check); Concurrent shares + feedbacks trên `recipeId=501` |
| 8 | **Kết quả mong đợi** | Dưới điều kiện cache lạnh hoặc độ trễ dịch vụ phụ trong kịch bản 'Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention)': trang công thức chính không bao giờ sập trắng trang và dữ liệu Outbox hội tụ chính xác: Tổng `shareCount` tăng đủ +15 và `FeedbackCount` tăng đủ +10 sau khi hội tụ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 99. E2E-COMMUNITY-0099 — Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0099 |
| 3 | **Tên kiểm thử** | Hành trình Community [Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox': Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay).<br>2. Thực hiện kịch bản: Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) (Concurrent shares + feedbacks trên `recipeId=501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Gửi Đồng thời & Khử trùng Bản tin Outbox' (Concurrent submissions/shares + duplicate MessageId replay); Concurrent shares + feedbacks trên `recipeId=501` |
| 8 | **Kết quả mong đợi** | Khi nhiều người dùng tương tác song song hoặc bản tin feedback/share được giao lại ở 'Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention)': bộ đếm FeedbackCount, Rating trung bình và ShareCount không bị cộng đúp hay mất lượt, giữ chuẩn: Tổng `shareCount` tăng đủ +15 và `FeedbackCount` tăng đủ +10 sau khi hội tụ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |

### 100. E2E-COMMUNITY-0100 — Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | E2E-COMMUNITY-0100 |
| 3 | **Tên kiểm thử** | Hành trình Community [Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS] — Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) [E2E-COMMUNITY-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E phản hồi, bình luận, đánh giá & chia sẻ ở nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS': Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape).<br>2. Thực hiện kịch bản: Gửi đồng thời 15 lượt chia sẻ & 10 đánh giá trên cùng 1 công thức từ nhiều người dùng không mất lượt đếm (Lost Update Prevention) (Concurrent shares + feedbacks trên `recipeId=501`) trên `/recipes/501`, `/feedback` hoặc `/admin?tab=feedback` qua Gateway :8000.<br>3. Kiểm tra CommunityDb, Outbox RabbitMQ, projection trên CatalogDb/Redis và NotificationDb. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Bình luận Tiếng Việt Dài & Chống Stored XSS' (Mobile 360x800; multiline Vietnamese UTF-8 + HTML/SVG XSS escape); Concurrent shares + feedbacks trên `recipeId=501` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nhận xét tiếng Việt nhiều dòng: khu vực bình luận/góp ý không vỡ khung, escape hoàn toàn thẻ HTML/script độc hại và đạt kết quả: Tổng `shareCount` tăng đủ +15 và `FeedbackCount` tăng đủ +10 sau khi hội tụ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: RecipeDetailPage & FeedbackPage & AdminFeedbackTab -> Gateway (Order -2/-1 overrides) -> community-service:5008 -> Outbox (feedback.submitted/deleted, recipe.shared) -> CatalogSyncConsumerWorker & NotificationEventProcessor. |
