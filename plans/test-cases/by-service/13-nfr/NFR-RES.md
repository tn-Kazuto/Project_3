# NFR-RES — Khả năng chịu lỗi, Tiêm sự cố (Chaos/Fault Injection), Transactional Outbox, DLQ & Suy giảm êm ái

- **Service / Miền kiểm thử:** `13-nfr` — Kiểm thử Phi Chức Năng Toàn Hệ Thống (Security · Performance · Resilience · Accessibility · Compatibility)
- **Thành phần & Công cụ liên quan:** `SQL Server 2022`, `Redis 7`, `RabbitMQ 3.13`, `Billing/Payment Services`, `Cloudinary/SMTP/Firebase Adapters`, `RabbitMqOutboxPublisherBase`, `RabbitMqTopicConsumerBase`, `DeliveryRetryPolicy`
- **Đặc tả SRS & Mã nguồn đối chiếu:** `srsdetails/files/02-srs-non-functional.md`, `shared/JamesThew.Shared.Messaging/*.cs`, `services/catalog/Services/CatalogEntitlementService.cs`, `services/contest/Services/RedisVoteGuard.cs`
- **Fixture & Cấu hình chuẩn:** 5 nhóm phụ thuộc x 5 chế độ lỗi (Connection Refusal, Timeout, Transient Recovery, Restart với Outbox đang chờ, Partial Transaction Rollback) x 2 góc kiểm chứng (đơn lẻ & replay lũy đẳng không nhân đôi).
- **Tổng số test case:** **50** (`Critical`: 32 · `Major`: 18 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường chuẩn hóa.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NFR-RES-0001` | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Từ chối kết nối (Container Stop trước request) [NFR-RES-0001] | Critical | Untested |
| 2 | `NFR-RES-0002` | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Từ chối kết nối (Container Stop trước request) [NFR-RES-0002] | Critical | Untested |
| 3 | `NFR-RES-0003` | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Treo truy vấn vượt ngưỡng Timeout (Query Stall) [NFR-RES-0003] | Critical | Untested |
| 4 | `NFR-RES-0004` | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Treo truy vấn vượt ngưỡng Timeout (Query Stall) [NFR-RES-0004] | Critical | Untested |
| 5 | `NFR-RES-0005` | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s) [NFR-RES-0005] | Critical | Untested |
| 6 | `NFR-RES-0006` | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s) [NFR-RES-0006] | Critical | Untested |
| 7 | `NFR-RES-0007` | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL [NFR-RES-0007] | Critical | Untested |
| 8 | `NFR-RES-0008` | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL [NFR-RES-0008] | Critical | Untested |
| 9 | `NFR-RES-0009` | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi) [NFR-RES-0009] | Critical | Untested |
| 10 | `NFR-RES-0010` | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi) [NFR-RES-0010] | Critical | Untested |
| 11 | `NFR-RES-0011` | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Từ chối kết nối (Redis dừng hoàn toàn) [NFR-RES-0011] | Critical | Untested |
| 12 | `NFR-RES-0012` | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Từ chối kết nối (Redis dừng hoàn toàn) [NFR-RES-0012] | Critical | Untested |
| 13 | `NFR-RES-0013` | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Độ trễ phản hồi Redis cao bất thường (Timeout) [NFR-RES-0013] | Major | Untested |
| 14 | `NFR-RES-0014` | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Độ trễ phản hồi Redis cao bất thường (Timeout) [NFR-RES-0014] | Major | Untested |
| 15 | `NFR-RES-0015` | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart) [NFR-RES-0015] | Critical | Untested |
| 16 | `NFR-RES-0016` | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart) [NFR-RES-0016] | Critical | Untested |
| 17 | `NFR-RES-0017` | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước [NFR-RES-0017] | Major | Untested |
| 18 | `NFR-RES-0018` | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước [NFR-RES-0018] | Major | Untested |
| 19 | `NFR-RES-0019` | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài [NFR-RES-0019] | Major | Untested |
| 20 | `NFR-RES-0020` | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài [NFR-RES-0020] | Major | Untested |
| 21 | `NFR-RES-0021` | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch) [NFR-RES-0021] | Critical | Untested |
| 22 | `NFR-RES-0022` | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch) [NFR-RES-0022] | Critical | Untested |
| 23 | `NFR-RES-0023` | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Broker treo Publisher Confirm / Mandatory Unroutable [NFR-RES-0023] | Critical | Untested |
| 24 | `NFR-RES-0024` | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Broker treo Publisher Confirm / Mandatory Unroutable [NFR-RES-0024] | Critical | Untested |
| 25 | `NFR-RES-0025` | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại [NFR-RES-0025] | Critical | Untested |
| 26 | `NFR-RES-0026` | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại [NFR-RES-0026] | Critical | Untested |
| 27 | `NFR-RES-0027` | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3` [NFR-RES-0027] | Critical | Untested |
| 28 | `NFR-RES-0028` | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3` [NFR-RES-0028] | Critical | Untested |
| 29 | `NFR-RES-0029` | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX) [NFR-RES-0029] | Major | Untested |
| 30 | `NFR-RES-0030` | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX) [NFR-RES-0030] | Major | Untested |
| 31 | `NFR-RES-0031` | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile` [NFR-RES-0031] | Critical | Untested |
| 32 | `NFR-RES-0032` | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile` [NFR-RES-0032] | Critical | Untested |
| 33 | `NFR-RES-0033` | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang [NFR-RES-0033] | Critical | Untested |
| 34 | `NFR-RES-0034` | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang [NFR-RES-0034] | Critical | Untested |
| 35 | `NFR-RES-0035` | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`) [NFR-RES-0035] | Critical | Untested |
| 36 | `NFR-RES-0036` | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`) [NFR-RES-0036] | Critical | Untested |
| 37 | `NFR-RES-0037` | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service` [NFR-RES-0037] | Critical | Untested |
| 38 | `NFR-RES-0038` | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service` [NFR-RES-0038] | Critical | Untested |
| 39 | `NFR-RES-0039` | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` dừng đối với tài khoản đã hết hạn gói [NFR-RES-0039] | Critical | Untested |
| 40 | `NFR-RES-0040` | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` dừng đối với tài khoản đã hết hạn gói [NFR-RES-0040] | Critical | Untested |
| 41 | `NFR-RES-0041` | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt [NFR-RES-0041] | Major | Untested |
| 42 | `NFR-RES-0042` | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt [NFR-RES-0042] | Major | Untested |
| 43 | `NFR-RES-0043` | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Upload tệp video lớn bị treo quá 5 phút trên mạng yếu [NFR-RES-0043] | Major | Untested |
| 44 | `NFR-RES-0044` | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Upload tệp video lớn bị treo quá 5 phút trên mạng yếu [NFR-RES-0044] | Major | Untested |
| 45 | `NFR-RES-0045` | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner [NFR-RES-0045] | Major | Untested |
| 46 | `NFR-RES-0046` | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner [NFR-RES-0046] | Major | Untested |
| 47 | `NFR-RES-0047` | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast [NFR-RES-0047] | Major | Untested |
| 48 | `NFR-RES-0048` | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast [NFR-RES-0048] | Major | Untested |
| 49 | `NFR-RES-0049` | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast [NFR-RES-0049] | Major | Untested |
| 50 | `NFR-RES-0050` | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast [NFR-RES-0050] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NFR-RES-0001 — Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Từ chối kết nối (Container Stop trước request) [NFR-RES-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0001 |
| 3 | **Tên kiểm thử** | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Từ chối kết nối (Container Stop trước request) [NFR-RES-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'SQL Server (`jamesthew-sqlserver:1433`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Từ chối kết nối (Container Stop trước request). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào SQL Server (`jamesthew-sqlserver:1433`).<br>2. Tiêm sự cố: Dừng SQL Server 20s (Từ chối kết nối (Container Stop trước request)).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục SQL Server (`jamesthew-sqlserver:1433`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='SQL Server (`jamesthew-sqlserver:1433`)'; mode='Single fault-injection execution & health/error verification'; Dừng SQL Server 20s |
| 8 | **Kết quả mong đợi** | Khi SQL Server (`jamesthew-sqlserver:1433`) gặp 'Từ chối kết nối (Container Stop trước request)': Endpoint `/health` chuyển `Unhealthy` hoặc API trả lỗi JSON chuẩn `500/503` (không lộ chuỗi kết nối/mật khẩu `sa`, không báo thành công giả). Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 2. NFR-RES-0002 — Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Từ chối kết nối (Container Stop trước request) [NFR-RES-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0002 |
| 3 | **Tên kiểm thử** | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Từ chối kết nối (Container Stop trước request) [NFR-RES-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'SQL Server (`jamesthew-sqlserver:1433`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Từ chối kết nối (Container Stop trước request). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào SQL Server (`jamesthew-sqlserver:1433`).<br>2. Tiêm sự cố: Dừng SQL Server 20s (Từ chối kết nối (Container Stop trước request)).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục SQL Server (`jamesthew-sqlserver:1433`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='SQL Server (`jamesthew-sqlserver:1433`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Dừng SQL Server 20s |
| 8 | **Kết quả mong đợi** | Khi SQL Server (`jamesthew-sqlserver:1433`) gặp 'Từ chối kết nối (Container Stop trước request)': Endpoint `/health` chuyển `Unhealthy` hoặc API trả lỗi JSON chuẩn `500/503` (không lộ chuỗi kết nối/mật khẩu `sa`, không báo thành công giả). Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 3. NFR-RES-0003 — Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Treo truy vấn vượt ngưỡng Timeout (Query Stall) [NFR-RES-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0003 |
| 3 | **Tên kiểm thử** | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Treo truy vấn vượt ngưỡng Timeout (Query Stall) [NFR-RES-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'SQL Server (`jamesthew-sqlserver:1433`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Treo truy vấn vượt ngưỡng Timeout (Query Stall). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào SQL Server (`jamesthew-sqlserver:1433`).<br>2. Tiêm sự cố: Tiêm độ trễ mạng/khóa bảng vượt CommandTimeout (Treo truy vấn vượt ngưỡng Timeout (Query Stall)).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục SQL Server (`jamesthew-sqlserver:1433`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='SQL Server (`jamesthew-sqlserver:1433`)'; mode='Single fault-injection execution & health/error verification'; Tiêm độ trễ mạng/khóa bảng vượt CommandTimeout |
| 8 | **Kết quả mong đợi** | Khi SQL Server (`jamesthew-sqlserver:1433`) gặp 'Treo truy vấn vượt ngưỡng Timeout (Query Stall)': Request được hủy có giới hạn (`CancellationToken`), không làm treo chết ThreadPool hay sập process Kestrel. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 4. NFR-RES-0004 — Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Treo truy vấn vượt ngưỡng Timeout (Query Stall) [NFR-RES-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0004 |
| 3 | **Tên kiểm thử** | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Treo truy vấn vượt ngưỡng Timeout (Query Stall) [NFR-RES-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'SQL Server (`jamesthew-sqlserver:1433`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Treo truy vấn vượt ngưỡng Timeout (Query Stall). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào SQL Server (`jamesthew-sqlserver:1433`).<br>2. Tiêm sự cố: Tiêm độ trễ mạng/khóa bảng vượt CommandTimeout (Treo truy vấn vượt ngưỡng Timeout (Query Stall)).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục SQL Server (`jamesthew-sqlserver:1433`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='SQL Server (`jamesthew-sqlserver:1433`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Tiêm độ trễ mạng/khóa bảng vượt CommandTimeout |
| 8 | **Kết quả mong đợi** | Khi SQL Server (`jamesthew-sqlserver:1433`) gặp 'Treo truy vấn vượt ngưỡng Timeout (Query Stall)': Request được hủy có giới hạn (`CancellationToken`), không làm treo chết ThreadPool hay sập process Kestrel. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 5. NFR-RES-0005 — Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s) [NFR-RES-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0005 |
| 3 | **Tên kiểm thử** | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s) [NFR-RES-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'SQL Server (`jamesthew-sqlserver:1433`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào SQL Server (`jamesthew-sqlserver:1433`).<br>2. Tiêm sự cố: Ngắt mạng SQL 5s rồi nối lại (Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s)).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục SQL Server (`jamesthew-sqlserver:1433`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='SQL Server (`jamesthew-sqlserver:1433`)'; mode='Single fault-injection execution & health/error verification'; Ngắt mạng SQL 5s rồi nối lại |
| 8 | **Kết quả mong đợi** | Khi SQL Server (`jamesthew-sqlserver:1433`) gặp 'Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s)': Connection pool EF Core tự mở lại kết nối mới sạch sẽ; các request tiếp theo thành công 100% không cần restart microservice. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 6. NFR-RES-0006 — Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s) [NFR-RES-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0006 |
| 3 | **Tên kiểm thử** | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s) [NFR-RES-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'SQL Server (`jamesthew-sqlserver:1433`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào SQL Server (`jamesthew-sqlserver:1433`).<br>2. Tiêm sự cố: Ngắt mạng SQL 5s rồi nối lại (Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s)).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục SQL Server (`jamesthew-sqlserver:1433`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='SQL Server (`jamesthew-sqlserver:1433`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Ngắt mạng SQL 5s rồi nối lại |
| 8 | **Kết quả mong đợi** | Khi SQL Server (`jamesthew-sqlserver:1433`) gặp 'Lỗi tạm thời rồi phục hồi (Transient Disconnect 5s)': Connection pool EF Core tự mở lại kết nối mới sạch sẽ; các request tiếp theo thành công 100% không cần restart microservice. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 7. NFR-RES-0007 — Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL [NFR-RES-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0007 |
| 3 | **Tên kiểm thử** | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL [NFR-RES-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'SQL Server (`jamesthew-sqlserver:1433`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào SQL Server (`jamesthew-sqlserver:1433`).<br>2. Tiêm sự cố: Ghi 5 bản tin `PublishedAtUtc = null` vào SQL rồi `docker restart` service (Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục SQL Server (`jamesthew-sqlserver:1433`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='SQL Server (`jamesthew-sqlserver:1433`)'; mode='Single fault-injection execution & health/error verification'; Ghi 5 bản tin `PublishedAtUtc = null` vào SQL rồi `docker restart` service |
| 8 | **Kết quả mong đợi** | Khi SQL Server (`jamesthew-sqlserver:1433`) gặp 'Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL': Ngay khi container khởi động lại, Outbox Publisher đọc lại các dòng chưa gửi từ SQL và phát đủ 100% không mất sự kiện. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 8. NFR-RES-0008 — Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL [NFR-RES-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0008 |
| 3 | **Tên kiểm thử** | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL [NFR-RES-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'SQL Server (`jamesthew-sqlserver:1433`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào SQL Server (`jamesthew-sqlserver:1433`).<br>2. Tiêm sự cố: Ghi 5 bản tin `PublishedAtUtc = null` vào SQL rồi `docker restart` service (Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục SQL Server (`jamesthew-sqlserver:1433`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='SQL Server (`jamesthew-sqlserver:1433`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Ghi 5 bản tin `PublishedAtUtc = null` vào SQL rồi `docker restart` service |
| 8 | **Kết quả mong đợi** | Khi SQL Server (`jamesthew-sqlserver:1433`) gặp 'Restart Microservice khi đang có Outbox / Lịch thông báo chờ xử lý trong SQL': Ngay khi container khởi động lại, Outbox Publisher đọc lại các dòng chưa gửi từ SQL và phát đủ 100% không mất sự kiện. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 9. NFR-RES-0009 — Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi) [NFR-RES-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0009 |
| 3 | **Tên kiểm thử** | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi) [NFR-RES-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'SQL Server (`jamesthew-sqlserver:1433`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào SQL Server (`jamesthew-sqlserver:1433`).<br>2. Tiêm sự cố: Giả lập lỗi trước `CommitAsync` trong `SelectWinnerAsync` / `CompleteUpload` / Checkout (Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi)).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục SQL Server (`jamesthew-sqlserver:1433`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='SQL Server (`jamesthew-sqlserver:1433`)'; mode='Single fault-injection execution & health/error verification'; Giả lập lỗi trước `CommitAsync` trong `SelectWinnerAsync` / `CompleteUpload` / Checkout |
| 8 | **Kết quả mong đợi** | Khi SQL Server (`jamesthew-sqlserver:1433`) gặp 'Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi)': Toàn bộ transaction rollback (`all-or-nothing` — `NFR-REL-02`); không có bản ghi nghiệp vụ mồ côi thiếu sự kiện tích hợp. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 10. NFR-RES-0010 — Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi) [NFR-RES-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0010 |
| 3 | **Tên kiểm thử** | Chịu lỗi [SQL Server (`jamesthew-sqlserver:1433`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi) [NFR-RES-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'SQL Server (`jamesthew-sqlserver:1433`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào SQL Server (`jamesthew-sqlserver:1433`).<br>2. Tiêm sự cố: Giả lập lỗi trước `CommitAsync` trong `SelectWinnerAsync` / `CompleteUpload` / Checkout (Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi)).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục SQL Server (`jamesthew-sqlserver:1433`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='SQL Server (`jamesthew-sqlserver:1433`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Giả lập lỗi trước `CommitAsync` trong `SelectWinnerAsync` / `CompleteUpload` / Checkout |
| 8 | **Kết quả mong đợi** | Khi SQL Server (`jamesthew-sqlserver:1433`) gặp 'Lỗi giữa chừng trong Transaction (Domain Write thành công nhưng ghi Outbox lỗi)': Toàn bộ transaction rollback (`all-or-nothing` — `NFR-REL-02`); không có bản ghi nghiệp vụ mồ côi thiếu sự kiện tích hợp. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 11. NFR-RES-0011 — Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Từ chối kết nối (Redis dừng hoàn toàn) [NFR-RES-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0011 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Từ chối kết nối (Redis dừng hoàn toàn) [NFR-RES-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Redis Cache & Vote Guard (`jamesthew-redis:6379`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Từ chối kết nối (Redis dừng hoàn toàn). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Redis Cache & Vote Guard (`jamesthew-redis:6379`).<br>2. Tiêm sự cố: Dừng container `jamesthew-redis` (Từ chối kết nối (Redis dừng hoàn toàn)).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Redis Cache & Vote Guard (`jamesthew-redis:6379`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Redis Cache & Vote Guard (`jamesthew-redis:6379`)'; mode='Single fault-injection execution & health/error verification'; Dừng container `jamesthew-redis` |
| 8 | **Kết quả mong đợi** | Khi Redis Cache & Vote Guard (`jamesthew-redis:6379`) gặp 'Từ chối kết nối (Redis dừng hoàn toàn)': `CatalogService` (`RedisCatalogCache`) và `ContestService` (`RedisVoteGuard`) tự động fallback sang SQL Server; người dùng vẫn đọc công thức và bình chọn bình thường không bị lỗi 500! Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 12. NFR-RES-0012 — Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Từ chối kết nối (Redis dừng hoàn toàn) [NFR-RES-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0012 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Từ chối kết nối (Redis dừng hoàn toàn) [NFR-RES-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Redis Cache & Vote Guard (`jamesthew-redis:6379`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Từ chối kết nối (Redis dừng hoàn toàn). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Redis Cache & Vote Guard (`jamesthew-redis:6379`).<br>2. Tiêm sự cố: Dừng container `jamesthew-redis` (Từ chối kết nối (Redis dừng hoàn toàn)).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Redis Cache & Vote Guard (`jamesthew-redis:6379`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Redis Cache & Vote Guard (`jamesthew-redis:6379`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Dừng container `jamesthew-redis` |
| 8 | **Kết quả mong đợi** | Khi Redis Cache & Vote Guard (`jamesthew-redis:6379`) gặp 'Từ chối kết nối (Redis dừng hoàn toàn)': `CatalogService` (`RedisCatalogCache`) và `ContestService` (`RedisVoteGuard`) tự động fallback sang SQL Server; người dùng vẫn đọc công thức và bình chọn bình thường không bị lỗi 500! Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 13. NFR-RES-0013 — Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Độ trễ phản hồi Redis cao bất thường (Timeout) [NFR-RES-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0013 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Độ trễ phản hồi Redis cao bất thường (Timeout) [NFR-RES-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Redis Cache & Vote Guard (`jamesthew-redis:6379`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Độ trễ phản hồi Redis cao bất thường (Timeout). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Redis Cache & Vote Guard (`jamesthew-redis:6379`).<br>2. Tiêm sự cố: Tiêm trễ 3s vào cổng `6379` (Độ trễ phản hồi Redis cao bất thường (Timeout)).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Redis Cache & Vote Guard (`jamesthew-redis:6379`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Redis Cache & Vote Guard (`jamesthew-redis:6379`)'; mode='Single fault-injection execution & health/error verification'; Tiêm trễ 3s vào cổng `6379` |
| 8 | **Kết quả mong đợi** | Khi Redis Cache & Vote Guard (`jamesthew-redis:6379`) gặp 'Độ trễ phản hồi Redis cao bất thường (Timeout)': Client Redis (`abortConnect=false`, bounded timeout) hủy nhanh thao tác cache và chuyển sang nguồn dữ liệu chính mà không treo trang. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 14. NFR-RES-0014 — Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Độ trễ phản hồi Redis cao bất thường (Timeout) [NFR-RES-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0014 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Độ trễ phản hồi Redis cao bất thường (Timeout) [NFR-RES-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Redis Cache & Vote Guard (`jamesthew-redis:6379`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Độ trễ phản hồi Redis cao bất thường (Timeout). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Redis Cache & Vote Guard (`jamesthew-redis:6379`).<br>2. Tiêm sự cố: Tiêm trễ 3s vào cổng `6379` (Độ trễ phản hồi Redis cao bất thường (Timeout)).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Redis Cache & Vote Guard (`jamesthew-redis:6379`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Redis Cache & Vote Guard (`jamesthew-redis:6379`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Tiêm trễ 3s vào cổng `6379` |
| 8 | **Kết quả mong đợi** | Khi Redis Cache & Vote Guard (`jamesthew-redis:6379`) gặp 'Độ trễ phản hồi Redis cao bất thường (Timeout)': Client Redis (`abortConnect=false`, bounded timeout) hủy nhanh thao tác cache và chuyển sang nguồn dữ liệu chính mà không treo trang. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 15. NFR-RES-0015 — Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart) [NFR-RES-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0015 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart) [NFR-RES-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Redis Cache & Vote Guard (`jamesthew-redis:6379`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Redis Cache & Vote Guard (`jamesthew-redis:6379`).<br>2. Tiêm sự cố: Restart `jamesthew-redis` trống dữ liệu (Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart)).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Redis Cache & Vote Guard (`jamesthew-redis:6379`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Redis Cache & Vote Guard (`jamesthew-redis:6379`)'; mode='Single fault-injection execution & health/error verification'; Restart `jamesthew-redis` trống dữ liệu |
| 8 | **Kết quả mong đợi** | Khi Redis Cache & Vote Guard (`jamesthew-redis:6379`) gặp 'Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart)': Không xảy ra rò rỉ nội dung Paid; cache danh mục và quyền `catalog:entitlement:{userId}` tự động được nạp ấm trở lại từ SQL. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 16. NFR-RES-0016 — Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart) [NFR-RES-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0016 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart) [NFR-RES-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Redis Cache & Vote Guard (`jamesthew-redis:6379`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Redis Cache & Vote Guard (`jamesthew-redis:6379`).<br>2. Tiêm sự cố: Restart `jamesthew-redis` trống dữ liệu (Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart)).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Redis Cache & Vote Guard (`jamesthew-redis:6379`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Redis Cache & Vote Guard (`jamesthew-redis:6379`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Restart `jamesthew-redis` trống dữ liệu |
| 8 | **Kết quả mong đợi** | Khi Redis Cache & Vote Guard (`jamesthew-redis:6379`) gặp 'Phục hồi sau khi Redis khởi động lại với bộ nhớ trống (Cold Restart)': Không xảy ra rò rỉ nội dung Paid; cache danh mục và quyền `catalog:entitlement:{userId}` tự động được nạp ấm trở lại từ SQL. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 17. NFR-RES-0017 — Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước [NFR-RES-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0017 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước [NFR-RES-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Redis Cache & Vote Guard (`jamesthew-redis:6379`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Redis Cache & Vote Guard (`jamesthew-redis:6379`).<br>2. Tiêm sự cố: Restart service ứng dụng trong khi Redis vẫn chạy (Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Redis Cache & Vote Guard (`jamesthew-redis:6379`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Redis Cache & Vote Guard (`jamesthew-redis:6379`)'; mode='Single fault-injection execution & health/error verification'; Restart service ứng dụng trong khi Redis vẫn chạy |
| 8 | **Kết quả mong đợi** | Khi Redis Cache & Vote Guard (`jamesthew-redis:6379`) gặp 'Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước': Kết nối lại `ConnectionMultiplexer` mượt mà, đọc/xóa các khóa JSON hiện hữu tương thích 100%. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 18. NFR-RES-0018 — Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước [NFR-RES-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0018 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước [NFR-RES-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Redis Cache & Vote Guard (`jamesthew-redis:6379`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Redis Cache & Vote Guard (`jamesthew-redis:6379`).<br>2. Tiêm sự cố: Restart service ứng dụng trong khi Redis vẫn chạy (Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Redis Cache & Vote Guard (`jamesthew-redis:6379`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Redis Cache & Vote Guard (`jamesthew-redis:6379`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Restart service ứng dụng trong khi Redis vẫn chạy |
| 8 | **Kết quả mong đợi** | Khi Redis Cache & Vote Guard (`jamesthew-redis:6379`) gặp 'Restart `catalog-service` / `contest-service` khi Redis đang giữ dữ liệu phiên trước': Kết nối lại `ConnectionMultiplexer` mượt mà, đọc/xóa các khóa JSON hiện hữu tương thích 100%. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 19. NFR-RES-0019 — Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài [NFR-RES-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0019 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài [NFR-RES-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Redis Cache & Vote Guard (`jamesthew-redis:6379`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Redis Cache & Vote Guard (`jamesthew-redis:6379`).<br>2. Tiêm sự cố: Chặn mạng Redis 2s đúng lúc `PUT /api/recipes/501` (Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Redis Cache & Vote Guard (`jamesthew-redis:6379`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Redis Cache & Vote Guard (`jamesthew-redis:6379`)'; mode='Single fault-injection execution & health/error verification'; Chặn mạng Redis 2s đúng lúc `PUT /api/recipes/501` |
| 8 | **Kết quả mong đợi** | Khi Redis Cache & Vote Guard (`jamesthew-redis:6379`) gặp 'Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài': Cập nhật SQL vẫn thành công và TTL ngắn của Redis đảm bảo dữ liệu tự hội tụ nhất quán sau tối đa chu kỳ TTL. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 20. NFR-RES-0020 — Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài [NFR-RES-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0020 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Redis Cache & Vote Guard (`jamesthew-redis:6379`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài [NFR-RES-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Redis Cache & Vote Guard (`jamesthew-redis:6379`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Redis Cache & Vote Guard (`jamesthew-redis:6379`).<br>2. Tiêm sự cố: Chặn mạng Redis 2s đúng lúc `PUT /api/recipes/501` (Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Redis Cache & Vote Guard (`jamesthew-redis:6379`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Redis Cache & Vote Guard (`jamesthew-redis:6379`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Chặn mạng Redis 2s đúng lúc `PUT /api/recipes/501` |
| 8 | **Kết quả mong đợi** | Khi Redis Cache & Vote Guard (`jamesthew-redis:6379`) gặp 'Mất đồng bộ tạm thời khi lệnh `InvalidateAsync` Redis gặp lỗi mạng đúng lúc Admin sửa bài': Cập nhật SQL vẫn thành công và TTL ngắn của Redis đảm bảo dữ liệu tự hội tụ nhất quán sau tối đa chu kỳ TTL. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 21. NFR-RES-0021 — Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch) [NFR-RES-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0021 |
| 3 | **Tên kiểm thử** | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch) [NFR-RES-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`).<br>2. Tiêm sự cố: Dừng `jamesthew-rabbitmq` -> thực hiện Đăng ký, Tạo Recipe, Chọn Winner (Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch)).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)'; mode='Single fault-injection execution & health/error verification'; Dừng `jamesthew-rabbitmq` -> thực hiện Đăng ký, Tạo Recipe, Chọn Winner |
| 8 | **Kết quả mong đợi** | Khi RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) gặp 'Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch)': API HTTP vẫn trả `200/201` bình thường vì sự kiện được ghi bền vững vào bảng SQL `*OutboxMessages`! Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 22. NFR-RES-0022 — Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch) [NFR-RES-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0022 |
| 3 | **Tên kiểm thử** | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch) [NFR-RES-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`).<br>2. Tiêm sự cố: Dừng `jamesthew-rabbitmq` -> thực hiện Đăng ký, Tạo Recipe, Chọn Winner (Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch)).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Dừng `jamesthew-rabbitmq` -> thực hiện Đăng ký, Tạo Recipe, Chọn Winner |
| 8 | **Kết quả mong đợi** | Khi RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) gặp 'Từ chối kết nối (RabbitMQ dừng trước khi thực hiện giao dịch)': API HTTP vẫn trả `200/201` bình thường vì sự kiện được ghi bền vững vào bảng SQL `*OutboxMessages`! Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 23. NFR-RES-0023 — Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Broker treo Publisher Confirm / Mandatory Unroutable [NFR-RES-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0023 |
| 3 | **Tên kiểm thử** | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Broker treo Publisher Confirm / Mandatory Unroutable [NFR-RES-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Broker treo Publisher Confirm / Mandatory Unroutable. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`).<br>2. Tiêm sự cố: Giả lập broker không ACK hoặc routing key không có queue (Broker treo Publisher Confirm / Mandatory Unroutable).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)'; mode='Single fault-injection execution & health/error verification'; Giả lập broker không ACK hoặc routing key không có queue |
| 8 | **Kết quả mong đợi** | Khi RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) gặp 'Broker treo Publisher Confirm / Mandatory Unroutable': `RabbitMqOutboxPublisherBase` (`publisherConfirmationTrackingEnabled: true, mandatory: true`) bắt lỗi, cắt thông điệp lỗi `<= 1000` ký tự qua `MarkFailedAsync` và giữ lại để thử lại chu kỳ sau. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 24. NFR-RES-0024 — Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Broker treo Publisher Confirm / Mandatory Unroutable [NFR-RES-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0024 |
| 3 | **Tên kiểm thử** | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Broker treo Publisher Confirm / Mandatory Unroutable [NFR-RES-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Broker treo Publisher Confirm / Mandatory Unroutable. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`).<br>2. Tiêm sự cố: Giả lập broker không ACK hoặc routing key không có queue (Broker treo Publisher Confirm / Mandatory Unroutable).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Giả lập broker không ACK hoặc routing key không có queue |
| 8 | **Kết quả mong đợi** | Khi RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) gặp 'Broker treo Publisher Confirm / Mandatory Unroutable': `RabbitMqOutboxPublisherBase` (`publisherConfirmationTrackingEnabled: true, mandatory: true`) bắt lỗi, cắt thông điệp lỗi `<= 1000` ký tự qua `MarkFailedAsync` và giữ lại để thử lại chu kỳ sau. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 25. NFR-RES-0025 — Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại [NFR-RES-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0025 |
| 3 | **Tên kiểm thử** | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại [NFR-RES-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`).<br>2. Tiêm sự cố: Dừng RabbitMQ 15s (tích tụ 10 sự kiện Outbox) -> bật lại RabbitMQ (Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)'; mode='Single fault-injection execution & health/error verification'; Dừng RabbitMQ 15s (tích tụ 10 sự kiện Outbox) -> bật lại RabbitMQ |
| 8 | **Kết quả mong đợi** | Khi RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) gặp 'Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại': Các consumer tự kết nối lại, khai báo lại exchange/queue và tiêu thụ sạch cả 10 sự kiện theo cơ chế at-least-once. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 26. NFR-RES-0026 — Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại [NFR-RES-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0026 |
| 3 | **Tên kiểm thử** | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại [NFR-RES-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`).<br>2. Tiêm sự cố: Dừng RabbitMQ 15s (tích tụ 10 sự kiện Outbox) -> bật lại RabbitMQ (Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Dừng RabbitMQ 15s (tích tụ 10 sự kiện Outbox) -> bật lại RabbitMQ |
| 8 | **Kết quả mong đợi** | Khi RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) gặp 'Phục hồi tự động của Consumer & Outbox sau khi RabbitMQ khởi động lại': Các consumer tự kết nối lại, khai báo lại exchange/queue và tiêu thụ sạch cả 10 sự kiện theo cơ chế at-least-once. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 27. NFR-RES-0027 — Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3` [NFR-RES-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0027 |
| 3 | **Tên kiểm thử** | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3` [NFR-RES-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3`. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`).<br>2. Tiêm sự cố: Đẩy bản tin JSON sai cấu trúc vào `jamesthew.notification.queue` / `jamesthew.catalog.sync.queue` (Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3`).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)'; mode='Single fault-injection execution & health/error verification'; Đẩy bản tin JSON sai cấu trúc vào `jamesthew.notification.queue` / `jamesthew.catalog.sync.queue` |
| 8 | **Kết quả mong đợi** | Khi RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) gặp 'Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3`': `DeliveryRetryPolicy` thử lại đúng số lần rồi `BasicNack(requeue: false)` chuyển bản tin vào `.dead.queue` (DLQ), KHÔNG làm kẹt các bản tin hợp lệ phía sau! Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 28. NFR-RES-0028 — Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3` [NFR-RES-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0028 |
| 3 | **Tên kiểm thử** | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3` [NFR-RES-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3`. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`).<br>2. Tiêm sự cố: Đẩy bản tin JSON sai cấu trúc vào `jamesthew.notification.queue` / `jamesthew.catalog.sync.queue` (Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3`).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Đẩy bản tin JSON sai cấu trúc vào `jamesthew.notification.queue` / `jamesthew.catalog.sync.queue` |
| 8 | **Kết quả mong đợi** | Khi RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) gặp 'Bản tin độc (Poison Message / JSON hỏng) vượt quá `MaxRetryAttempts = 3`': `DeliveryRetryPolicy` thử lại đúng số lần rồi `BasicNack(requeue: false)` chuyển bản tin vào `.dead.queue` (DLQ), KHÔNG làm kẹt các bản tin hợp lệ phía sau! Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 29. NFR-RES-0029 — Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX) [NFR-RES-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0029 |
| 3 | **Tên kiểm thử** | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX) [NFR-RES-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`).<br>2. Tiêm sự cố: Tạo sẵn legacy queue không có `x-dead-letter-exchange` rồi khởi động consumer mới (Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX)).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)'; mode='Single fault-injection execution & health/error verification'; Tạo sẵn legacy queue không có `x-dead-letter-exchange` rồi khởi động consumer mới |
| 8 | **Kết quả mong đợi** | Khi RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) gặp 'Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX)': `RabbitMqTopicConsumerBase` tự phục hồi 2 tầng (xóa an toàn nếu rỗng hoặc fallback `QueueDeclarePassiveAsync` nếu còn tin nhắn) không làm crash worker. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 30. NFR-RES-0030 — Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX) [NFR-RES-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0030 |
| 3 | **Tên kiểm thử** | Chịu lỗi [RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX) [NFR-RES-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`).<br>2. Tiêm sự cố: Tạo sẵn legacy queue không có `x-dead-letter-exchange` rồi khởi động consumer mới (Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX)).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Tạo sẵn legacy queue không có `x-dead-letter-exchange` rồi khởi động consumer mới |
| 8 | **Kết quả mong đợi** | Khi RabbitMQ Message Broker (`jamesthew-rabbitmq:5672`) gặp 'Xung đột cấu hình Queue cũ (`406 PRECONDITION_FAILED` khi nâng cấp thêm DLX)': `RabbitMqTopicConsumerBase` tự phục hồi 2 tầng (xóa an toàn nếu rỗng hoặc fallback `QueueDeclarePassiveAsync` nếu còn tin nhắn) không làm crash worker. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 31. NFR-RES-0031 — Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile` [NFR-RES-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0031 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile` [NFR-RES-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): `payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile`. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`).<br>2. Tiêm sự cố: Dừng `payment-service` -> gửi yêu cầu checkout (`payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile`).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)'; mode='Single fault-injection execution & health/error verification'; Dừng `payment-service` -> gửi yêu cầu checkout |
| 8 | **Kết quả mong đợi** | Khi Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) gặp '`payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile`': `billing-service` không tạo gói Active giả; trả mã lỗi dịch vụ thanh toán gián đoạn và UI hướng dẫn thử lại an toàn. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 32. NFR-RES-0032 — Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile` [NFR-RES-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0032 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile` [NFR-RES-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): `payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile`. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`).<br>2. Tiêm sự cố: Dừng `payment-service` -> gửi yêu cầu checkout (`payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile`).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Dừng `payment-service` -> gửi yêu cầu checkout |
| 8 | **Kết quả mong đợi** | Khi Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) gặp '`payment-service` dừng khi khách bấm thanh toán trên `/register` hoặc `/profile`': `billing-service` không tạo gói Active giả; trả mã lỗi dịch vụ thanh toán gián đoạn và UI hướng dẫn thử lại an toàn. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 33. NFR-RES-0033 — Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang [NFR-RES-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0033 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang [NFR-RES-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): `billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`).<br>2. Tiêm sự cố: Tiêm trễ vượt timeout trên `billing-service:5002` (`billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)'; mode='Single fault-injection execution & health/error verification'; Tiêm trễ vượt timeout trên `billing-service:5002` |
| 8 | **Kết quả mong đợi** | Khi Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) gặp '`billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang': `AuthService` bắt ngoại lệ, không cấp quyền VIP giả, trả thông báo tài khoản đang chờ kích hoạt và cho phép hoàn tất từ `/profile`. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 34. NFR-RES-0034 — Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang [NFR-RES-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0034 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang [NFR-RES-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): `billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`).<br>2. Tiêm sự cố: Tiêm trễ vượt timeout trên `billing-service:5002` (`billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Tiêm trễ vượt timeout trên `billing-service:5002` |
| 8 | **Kết quả mong đợi** | Khi Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) gặp '`billing-service` treo vượt timeout khi `AuthService.RegisterWithBillingAsync` gọi sang': `AuthService` bắt ngoại lệ, không cấp quyền VIP giả, trả thông báo tài khoản đang chờ kích hoạt và cho phép hoàn tất từ `/profile`. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 35. NFR-RES-0035 — Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`) [NFR-RES-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0035 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`) [NFR-RES-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): `billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`).<br>2. Tiêm sự cố: Lần 1 trả 503 -> Lần 2 trả 200 với cùng `Idempotency-Key` (`billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`)).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)'; mode='Single fault-injection execution & health/error verification'; Lần 1 trả 503 -> Lần 2 trả 200 với cùng `Idempotency-Key` |
| 8 | **Kết quả mong đợi** | Khi Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) gặp '`billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`)': Chỉ tạo ĐÚNG 1 giao dịch thu tiền và ĐÚNG 1 chu kỳ cộng hạn gói (không trừ tiền kép). Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 36. NFR-RES-0036 — Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`) [NFR-RES-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0036 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`) [NFR-RES-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): `billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`). |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`).<br>2. Tiêm sự cố: Lần 1 trả 503 -> Lần 2 trả 200 với cùng `Idempotency-Key` (`billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`)).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Lần 1 trả 503 -> Lần 2 trả 200 với cùng `Idempotency-Key` |
| 8 | **Kết quả mong đợi** | Khi Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) gặp '`billing-service` lỗi tạm thời lần 1 rồi phục hồi ở lần bấm Retry thứ 2 (cùng `Idempotency-Key`)': Chỉ tạo ĐÚNG 1 giao dịch thu tiền và ĐÚNG 1 chu kỳ cộng hạn gói (không trừ tiền kép). Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 37. NFR-RES-0037 — Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service` [NFR-RES-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0037 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service` [NFR-RES-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): `billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`).<br>2. Tiêm sự cố: Dừng `billing-service` sau khi quyền đã đồng bộ sang `CatalogDbContext.UserEntitlements` (`billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service`).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)'; mode='Single fault-injection execution & health/error verification'; Dừng `billing-service` sau khi quyền đã đồng bộ sang `CatalogDbContext.UserEntitlements` |
| 8 | **Kết quả mong đợi** | Khi Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) gặp '`billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service`': Nhờ kiến trúc projection cục bộ + Redis (`CatalogEntitlementService`), Member Active VẪN đọc bình thường toàn bộ công thức Paid! Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 38. NFR-RES-0038 — Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service` [NFR-RES-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0038 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service` [NFR-RES-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): `billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service`. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`).<br>2. Tiêm sự cố: Dừng `billing-service` sau khi quyền đã đồng bộ sang `CatalogDbContext.UserEntitlements` (`billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service`).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Dừng `billing-service` sau khi quyền đã đồng bộ sang `CatalogDbContext.UserEntitlements` |
| 8 | **Kết quả mong đợi** | Khi Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) gặp '`billing-service` dừng trong khi Member đang đọc công thức Paid trên `catalog-service`': Nhờ kiến trúc projection cục bộ + Redis (`CatalogEntitlementService`), Member Active VẪN đọc bình thường toàn bộ công thức Paid! Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 39. NFR-RES-0039 — Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` dừng đối với tài khoản đã hết hạn gói [NFR-RES-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0039 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — `billing-service` dừng đối với tài khoản đã hết hạn gói [NFR-RES-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): `billing-service` dừng đối với tài khoản đã hết hạn gói. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`).<br>2. Tiêm sự cố: Dừng `billing-service`; Member có projection hết hạn gọi `/api/recipes/502` (`billing-service` dừng đối với tài khoản đã hết hạn gói).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)'; mode='Single fault-injection execution & health/error verification'; Dừng `billing-service`; Member có projection hết hạn gọi `/api/recipes/502` |
| 8 | **Kết quả mong đợi** | Khi Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) gặp '`billing-service` dừng đối với tài khoản đã hết hạn gói': Fail-closed: `CatalogEntitlementService` trả `SubscriptionAccess.Inactive`, tuyệt đối không mở khóa nhầm bài trả phí. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 40. NFR-RES-0040 — Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` dừng đối với tài khoản đã hết hạn gói [NFR-RES-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0040 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — `billing-service` dừng đối với tài khoản đã hết hạn gói [NFR-RES-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): `billing-service` dừng đối với tài khoản đã hết hạn gói. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`).<br>2. Tiêm sự cố: Dừng `billing-service`; Member có projection hết hạn gọi `/api/recipes/502` (`billing-service` dừng đối với tài khoản đã hết hạn gói).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`)'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Dừng `billing-service`; Member có projection hết hạn gọi `/api/recipes/502` |
| 8 | **Kết quả mong đợi** | Khi Dịch vụ Nội bộ Billing & Payment (`billing-service:5002` & `payment-service:5005`) gặp '`billing-service` dừng đối với tài khoản đã hết hạn gói': Fail-closed: `CatalogEntitlementService` trả `SubscriptionAccess.Inactive`, tuyệt đối không mở khóa nhầm bài trả phí. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 41. NFR-RES-0041 — Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt [NFR-RES-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0041 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt [NFR-RES-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push.<br>2. Tiêm sự cố: Mock `uploadUrl` từ chối kết nối (Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push'; mode='Single fault-injection execution & health/error verification'; Mock `uploadUrl` từ chối kết nối |
| 8 | **Kết quả mong đợi** | Khi Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push gặp 'Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt': `mediaUpload.js` báo lỗi kết nối Cloudinary rõ ràng, không gọi `/complete` và không lưu URL ảnh hỏng vào Recipe. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 42. NFR-RES-0042 — Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt [NFR-RES-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0042 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt [NFR-RES-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push.<br>2. Tiêm sự cố: Mock `uploadUrl` từ chối kết nối (Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Mock `uploadUrl` từ chối kết nối |
| 8 | **Kết quả mong đợi** | Khi Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push gặp 'Cloudinary không phản hồi hoặc trả 500 ở Bước 2 Upload trực tiếp từ trình duyệt': `mediaUpload.js` báo lỗi kết nối Cloudinary rõ ràng, không gọi `/complete` và không lưu URL ảnh hỏng vào Recipe. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 43. NFR-RES-0043 — Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Upload tệp video lớn bị treo quá 5 phút trên mạng yếu [NFR-RES-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0043 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Upload tệp video lớn bị treo quá 5 phút trên mạng yếu [NFR-RES-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Upload tệp video lớn bị treo quá 5 phút trên mạng yếu. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push.<br>2. Tiêm sự cố: Giả lập kết nối upload treo > 300.000ms (Upload tệp video lớn bị treo quá 5 phút trên mạng yếu).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push'; mode='Single fault-injection execution & health/error verification'; Giả lập kết nối upload treo > 300.000ms |
| 8 | **Kết quả mong đợi** | Khi Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push gặp 'Upload tệp video lớn bị treo quá 5 phút trên mạng yếu': `AbortController` trên `mediaUpload.js` tự ngắt đúng hạn 5 phút, dọn sạch timer và trả lại quyền điều khiển form cho người dùng. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 44. NFR-RES-0044 — Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Upload tệp video lớn bị treo quá 5 phút trên mạng yếu [NFR-RES-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0044 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Upload tệp video lớn bị treo quá 5 phút trên mạng yếu [NFR-RES-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Upload tệp video lớn bị treo quá 5 phút trên mạng yếu. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push.<br>2. Tiêm sự cố: Giả lập kết nối upload treo > 300.000ms (Upload tệp video lớn bị treo quá 5 phút trên mạng yếu).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Giả lập kết nối upload treo > 300.000ms |
| 8 | **Kết quả mong đợi** | Khi Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push gặp 'Upload tệp video lớn bị treo quá 5 phút trên mạng yếu': `AbortController` trên `mediaUpload.js` tự ngắt đúng hạn 5 phút, dọn sạch timer và trả lại quyền điều khiển form cho người dùng. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 45. NFR-RES-0045 — Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner [NFR-RES-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0045 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner [NFR-RES-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push.<br>2. Tiêm sự cố: Cấu hình `Smtp__Host` trống hoặc cổng đóng (Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push'; mode='Single fault-injection execution & health/error verification'; Cấu hình `Smtp__Host` trống hoặc cổng đóng |
| 8 | **Kết quả mong đợi** | Khi Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push gặp 'Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner': Hộp thư thông báo in-app và SignalR realtime vẫn hoạt động bình thường; lỗi SMTP được cô lập/ghi log mà không làm sập `notification-service`. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 46. NFR-RES-0046 — Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner [NFR-RES-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0046 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner [NFR-RES-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push.<br>2. Tiêm sự cố: Cấu hình `Smtp__Host` trống hoặc cổng đóng (Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Cấu hình `Smtp__Host` trống hoặc cổng đóng |
| 8 | **Kết quả mong đợi** | Khi Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push gặp 'Máy chủ SMTP từ chối kết nối hoặc chưa cấu hình khi gửi email kích hoạt gói / vinh danh Winner': Hộp thư thông báo in-app và SignalR realtime vẫn hoạt động bình thường; lỗi SMTP được cô lập/ghi log mà không làm sập `notification-service`. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 47. NFR-RES-0047 — Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast [NFR-RES-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0047 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast [NFR-RES-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push.<br>2. Tiêm sự cố: Thiếu `Firebase__CredentialsPath` hoặc FCM trả 503 (Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push'; mode='Single fault-injection execution & health/error verification'; Thiếu `Firebase__CredentialsPath` hoặc FCM trả 503 |
| 8 | **Kết quả mong đợi** | Khi Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push gặp 'Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast': `AdminNotificationsTab` báo rõ trạng thái push degraded; toàn bộ người dùng vẫn nhận đủ thông báo qua Inbox REST & SignalR WebSocket. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 48. NFR-RES-0048 — Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast [NFR-RES-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0048 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast [NFR-RES-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push.<br>2. Tiêm sự cố: Thiếu `Firebase__CredentialsPath` hoặc FCM trả 503 (Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push'; mode='Post-recovery replay & zero-duplicate idempotency verification'; Thiếu `Firebase__CredentialsPath` hoặc FCM trả 503 |
| 8 | **Kết quả mong đợi** | Khi Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push gặp 'Dịch vụ Firebase FCM lỗi mạng hoặc chưa nạp credentials khi Admin gửi Broadcast': `AdminNotificationsTab` báo rõ trạng thái push degraded; toàn bộ người dùng vẫn nhận đủ thông báo qua Inbox REST & SignalR WebSocket. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 49. NFR-RES-0049 — Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast [NFR-RES-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0049 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi) — Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast [NFR-RES-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push' gặp sự cố (Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi): Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push.<br>2. Tiêm sự cố: 1 token chết + 4 token sống trong cùng lô gửi (Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast).<br>3. Thực thi hành động theo góc độ 'Kịch bản Đơn lẻ & Xác minh Hợp đồng Lỗi'.<br>4. Khôi phục Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push'; mode='Single fault-injection execution & health/error verification'; 1 token chết + 4 token sống trong cùng lô gửi |
| 8 | **Kết quả mong đợi** | Khi Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push gặp 'Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast': `FirebasePushDispatcher` gửi thành công cho 4 thiết bị sống và tự động xóa token chết khỏi DB, không làm hỏng cả lô. Ở lần tiêm sự cố trực tiếp: phản hồi HTTP/UI/Health tuân thủ đúng hợp đồng chịu lỗi trong thời gian giới hạn, không treo process hay lộ thông tin nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |

### 50. NFR-RES-0050 — Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast [NFR-RES-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | NFR-RES-0050 |
| 3 | **Tên kiểm thử** | Chịu lỗi [Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push] (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)) — Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast [NFR-RES-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khả năng chịu lỗi và tự phục hồi khi phụ thuộc 'Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push' gặp sự cố (Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)): Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast. |
| 5 | **Môi trường kiểm thử** | Môi trường Chaos & Resilience QA cô lập trên mạng Docker `jamesthew-internal-net`; tiêm lỗi có kiểm soát (pause/stop/restart container, tc netem latency/timeout, mock provider 503) trên từng dependency mà không chạm hạ tầng ngoài. |
| 6 | **Các bước thực hiện** | 1. Ghi nhận snapshot trạng thái DB/Outbox/Health trước khi tiêm lỗi vào Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push.<br>2. Tiêm sự cố: 1 token chết + 4 token sống trong cùng lô gửi (Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast).<br>3. Thực thi hành động theo góc độ 'Phát lại / Retry sau Phục hồi (Chống Nhân đôi Dữ liệu)'.<br>4. Khôi phục Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push và đối chiếu trạng thái hội tụ. |
| 7 | **Dữ liệu để kiểm thử** | dependency='Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push'; mode='Post-recovery replay & zero-duplicate idempotency verification'; 1 token chết + 4 token sống trong cùng lô gửi |
| 8 | **Kết quả mong đợi** | Khi Nhà cung cấp Bên ngoài: Cloudinary, SMTP Email & Firebase FCM Push gặp 'Một số token thiết bị FCM hết hiệu lực (`UNREGISTERED`) nằm lẫn trong danh sách nhận Broadcast': `FirebasePushDispatcher` gửi thành công cho 4 thiết bị sống và tự động xóa token chết khỏi DB, không làm hỏng cả lô. Sau khi phụ thuộc phục hồi và thực hiện retry/phát lại Outbox: dữ liệu hội tụ đầy đủ 100%, tuyệt đối không phát sinh giao dịch, bản tin hay thông báo nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md; RabbitMqOutboxPublisherBase; RabbitMqTopicConsumerBase; DeliveryRetryPolicy; health checks. |
