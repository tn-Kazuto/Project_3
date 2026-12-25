# SH-OUTBOX — RabbitMQ Connection Helper & Outbox Publisher Base (Publisher Confirms, Batch Drain & Fault Recovery)

- **Service / Thư viện:** `10-shared` — `JamesThew.Shared.Contracts` & `JamesThew.Shared.Messaging` (.NET 10)
- **Phạm vi lớp & thành phần:** `RabbitMqConnectionHelper` (`IsEnabled`, `CreateFactory`), `OutboxPendingMessage`, `RabbitMqOutboxPublisherBase` (`BatchSize = 20`, `IdleDelay = 1s`, `PublishBatchAsync`, `FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`)
- **Mã nguồn đối chiếu:** `shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs`, `shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs`, `shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs`
- **Fixture chuẩn:** RabbitMQ 3.13 QA broker + channel confirm spy + SQL Outbox giả lập cho cả 5 dịch vụ phát (`Billing`, `Catalog`, `Contest`, `Community`, `Media`); kiểm thử ACK/NACK, `mandatory: true` unroutable return, cắt chuỗi lỗi `[..1000]`, cửa sổ at-least-once khi SQL lỗi sau publish, tự nối lại mỗi 5s và hủy `stoppingToken` êm ái.
- **Tổng số test case:** **90** (`Critical`: 29 · `Major`: 52 · `Minor`: 9)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `SH-OUTBOX-0001` | `RabbitMqConnectionHelper.IsEnabled` mặc định trả về `true` khi vắng khóa `RabbitMQ:Enabled` [SH-OUTBOX-0001] | Critical | Untested |
| 2 | `SH-OUTBOX-0002` | `IsEnabled` trả về `true` khi cấu hình `RabbitMQ:Enabled = "true"` (không phân biệt hoa-thường) [SH-OUTBOX-0002] | Major | Untested |
| 3 | `SH-OUTBOX-0003` | `IsEnabled` trả về `false` khi cấu hình `RabbitMQ:Enabled = "false"` [SH-OUTBOX-0003] | Critical | Untested |
| 4 | `SH-OUTBOX-0004` | `IsEnabled` nhận biến môi trường ghi đè `RabbitMQ__Enabled=false` trong Docker/TestHost [SH-OUTBOX-0004] | Major | Untested |
| 5 | `SH-OUTBOX-0005` | `CreateFactory` ánh xạ đầy đủ 4 tham số `HostName`, `Port`, `UserName`, `Password` từ `IConfiguration` [SH-OUTBOX-0005] | Critical | Untested |
| 6 | `SH-OUTBOX-0006` | `CreateFactory` dùng giá trị mặc định `HostName = "localhost"` khi khóa `RabbitMQ:HostName` bị khuyết (`null`) [SH-OUTBOX-0006] | Major | Untested |
| 7 | `SH-OUTBOX-0007` | `CreateFactory` dùng cổng mặc định `Port = 5672` khi khóa `RabbitMQ:Port` bị khuyết [SH-OUTBOX-0007] | Major | Untested |
| 8 | `SH-OUTBOX-0008` | `CreateFactory` nhận cổng AMQP tùy chỉnh `RabbitMQ:Port = "5673"` cho container test song song [SH-OUTBOX-0008] | Major | Untested |
| 9 | `SH-OUTBOX-0009` | Kiểm toán bảo mật: `CreateFactory` gán `UserName = ""` (chuỗi rỗng, KHÔNG dùng `"guest"` ngầm) khi thiếu cấu hình [SH-OUTBOX-0009] | Critical | Untested |
| 10 | `SH-OUTBOX-0010` | Kiểm toán bảo mật: `CreateFactory` gán `Password = ""` (chuỗi rỗng, KHÔNG dùng `"guest"` ngầm) khi thiếu cấu hình [SH-OUTBOX-0010] | Critical | Untested |
| 11 | `SH-OUTBOX-0011` | Hợp đồng positional record `OutboxPendingMessage(long PersistenceKey, string MessageId, string RoutingKey, string Payload)` [SH-OUTBOX-0011] | Major | Untested |
| 12 | `SH-OUTBOX-0012` | Hỗ trợ khóa chính 64-bit `PersistenceKey = long.MaxValue` trên `OutboxPendingMessage` [SH-OUTBOX-0012] | Major | Untested |
| 13 | `SH-OUTBOX-0013` | Khởi tạo cấu hình Outbox Publisher riêng cho `billing-service` (`ProducerName` phân biệt) [SH-OUTBOX-0013] | Major | Untested |
| 14 | `SH-OUTBOX-0014` | Khởi tạo cấu hình Outbox Publisher riêng cho `catalog-service` [SH-OUTBOX-0014] | Major | Untested |
| 15 | `SH-OUTBOX-0015` | Khởi tạo cấu hình Outbox Publisher riêng cho `contest-service` [SH-OUTBOX-0015] | Major | Untested |
| 16 | `SH-OUTBOX-0016` | Khởi tạo cấu hình Outbox Publisher riêng cho `community-service` [SH-OUTBOX-0016] | Major | Untested |
| 17 | `SH-OUTBOX-0017` | Khởi tạo cấu hình Outbox Publisher riêng cho `media-service` [SH-OUTBOX-0017] | Major | Untested |
| 18 | `SH-OUTBOX-0018` | Fail-fast khi cấu hình sai kiểu boolean `RabbitMQ:Enabled = "invalid_bool"` [SH-OUTBOX-0018] | Minor | Untested |
| 19 | `SH-OUTBOX-0019` | Fail-fast khi cấu hình sai kiểu số nguyên `RabbitMQ:Port = "not_a_port"` [SH-OUTBOX-0019] | Minor | Untested |
| 20 | `SH-OUTBOX-0020` | Kiểm toán toán tử `??` khi `RabbitMQ:HostName = ""` (chuỗi rỗng tường minh khác `null`) [SH-OUTBOX-0020] | Major | Untested |
| 21 | `SH-OUTBOX-0021` | Tính độc lập giữa hai lần gọi `CreateFactory` liên tiếp trên hai `IConfiguration` khác nhau [SH-OUTBOX-0021] | Minor | Untested |
| 22 | `SH-OUTBOX-0022` | `RabbitMqOutboxPublisherBase.ExecuteAsync` thoát êm ái ngay khi `RabbitMQ:Enabled = false` [SH-OUTBOX-0022] | Critical | Untested |
| 23 | `SH-OUTBOX-0023` | Kênh gửi bật bắt buộc `publisherConfirmationsEnabled: true` và `publisherConfirmationTrackingEnabled: true` [SH-OUTBOX-0023] | Critical | Untested |
| 24 | `SH-OUTBOX-0024` | Khai báo idempotent exchange `jamesthew.events` kiểu `topic`, `durable: true`, `autoDelete: false` [SH-OUTBOX-0024] | Critical | Untested |
| 25 | `SH-OUTBOX-0025` | Luồng chuẩn phát 1 message Outbox: gửi với `mandatory: true`, chờ broker ACK rồi mới gọi `MarkPublishedAsync` [SH-OUTBOX-0025] | Critical | Untested |
| 26 | `SH-OUTBOX-0026` | Thuộc tính AMQP `BasicProperties.ContentType` luôn đặt `"application/json"` [SH-OUTBOX-0026] | Major | Untested |
| 27 | `SH-OUTBOX-0027` | Thuộc tính AMQP `BasicProperties.DeliveryMode` luôn đặt `DeliveryModes.Persistent` (`2`) [SH-OUTBOX-0027] | Critical | Untested |
| 28 | `SH-OUTBOX-0028` | Ánh xạ chính xác `OutboxPendingMessage.MessageId` sang `BasicProperties.MessageId` [SH-OUTBOX-0028] | Critical | Untested |
| 29 | `SH-OUTBOX-0029` | Ánh xạ `OutboxPendingMessage.RoutingKey` sang `BasicProperties.Type` [SH-OUTBOX-0029] | Major | Untested |
| 30 | `SH-OUTBOX-0030` | Ánh xạ `ProducerName` của lớp con sang `BasicProperties.AppId` [SH-OUTBOX-0030] | Major | Untested |
| 31 | `SH-OUTBOX-0031` | Đính kèm header chuẩn `x-schema-version = 1` (`MessagingConstants.DefaultSchemaVersion`) [SH-OUTBOX-0031] | Major | Untested |
| 32 | `SH-OUTBOX-0032` | Đính kèm header chuẩn `x-event-type` trùng khớp `OutboxPendingMessage.RoutingKey` [SH-OUTBOX-0032] | Major | Untested |
| 33 | `SH-OUTBOX-0033` | Đính kèm header chuẩn `x-producer` trùng khớp `ProducerName` [SH-OUTBOX-0033] | Major | Untested |
| 34 | `SH-OUTBOX-0034` | Mốc thời gian `publishedAtUtc` truyền vào `MarkPublishedAsync` luôn ở chuẩn UTC (`DateTimeKind.Utc`) [SH-OUTBOX-0034] | Major | Untested |
| 35 | `SH-OUTBOX-0035` | Vòng đời `AsyncServiceScope`: tạo mới và `DisposeAsync` đúng 1 scope cho mỗi lần gọi `PublishBatchAsync` [SH-OUTBOX-0035] | Critical | Untested |
| 36 | `SH-OUTBOX-0036` | Khi hàng đợi Outbox rỗng (`0` dòng chờ), worker nghỉ đúng `IdleDelay` (mặc định `1 giây`) và không phát message rác [SH-OUTBOX-0036] | Major | Untested |
| 37 | `SH-OUTBOX-0037` | Xả nhanh không nghỉ (`0ms IdleDelay`) khi batch trả về đủ `BatchSize` mặc định `20` bản ghi [SH-OUTBOX-0037] | Major | Untested |
| 38 | `SH-OUTBOX-0038` | Xả tồn đọng lớn 55 bản ghi qua 3 batch liên tiếp (`20 + 20 + 15`) rồi mới nghỉ ở chu kỳ thứ 4 (`0`) [SH-OUTBOX-0038] | Major | Untested |
| 39 | `SH-OUTBOX-0039` | Lớp con ghi đè `virtual BatchSize = 50` và `virtual IdleDelay = 250ms` được lớp cơ sở tôn trọng [SH-OUTBOX-0039] | Minor | Untested |
| 40 | `SH-OUTBOX-0040` | Phát hỗn hợp 11 loại sự kiện khác nhau trong cùng một batch 11 dòng không trộn lẫn metadata [SH-OUTBOX-0040] | Major | Untested |
| 41 | `SH-OUTBOX-0041` | Bảo toàn tuyệt đối byte UTF-8 tiếng Việt và ký hiệu tiền tệ/nhiệt độ trong `Payload` khi gửi qua `BasicPublishAsync` [SH-OUTBOX-0041] | Major | Untested |
| 42 | `SH-OUTBOX-0042` | Bảo toàn thứ tự phát tuần tự (FIFO) cho chuỗi sự kiện cùng thực thể trong một batch (`101 -> 102 -> 103`) [SH-OUTBOX-0042] | Critical | Untested |
| 43 | `SH-OUTBOX-0043` | Phát thành công sự kiện `SubscriptionActivatedEvent` với routing key `subscription.activated` từ `billing-service` tới queue đã bind [SH-OUTBOX-0043] | Major | Untested |
| 44 | `SH-OUTBOX-0044` | Phát thành công sự kiện `SubscriptionExpiredEvent` với routing key `subscription.expired` từ `billing-service` tới queue đã bind [SH-OUTBOX-0044] | Major | Untested |
| 45 | `SH-OUTBOX-0045` | Phát thành công sự kiện `RecipePublishedEvent` với routing key `recipe.published` từ `catalog-service` tới queue đã bind [SH-OUTBOX-0045] | Major | Untested |
| 46 | `SH-OUTBOX-0046` | Phát thành công sự kiện `TipPublishedEvent` với routing key `tip.published` từ `catalog-service` tới queue đã bind [SH-OUTBOX-0046] | Major | Untested |
| 47 | `SH-OUTBOX-0047` | Phát thành công sự kiện `ContestCreatedEvent` với routing key `contest.created` từ `contest-service` tới queue đã bind [SH-OUTBOX-0047] | Major | Untested |
| 48 | `SH-OUTBOX-0048` | Phát thành công sự kiện `ContestWinnerAnnouncedEvent` với routing key `contest.announced` từ `contest-service` tới queue đã bind [SH-OUTBOX-0048] | Major | Untested |
| 49 | `SH-OUTBOX-0049` | Phát thành công sự kiện `ContestVoteCastedEvent` với routing key `contest.vote.casted` từ `contest-service` tới queue đã bind [SH-OUTBOX-0049] | Major | Untested |
| 50 | `SH-OUTBOX-0050` | Phát thành công sự kiện `FeedbackSubmittedEvent` với routing key `feedback.submitted` từ `community-service` tới queue đã bind [SH-OUTBOX-0050] | Major | Untested |
| 51 | `SH-OUTBOX-0051` | Phát thành công sự kiện `RecipeSharedEvent` với routing key `recipe.shared` từ `community-service` tới queue đã bind [SH-OUTBOX-0051] | Major | Untested |
| 52 | `SH-OUTBOX-0052` | Phát thành công sự kiện `MediaUploadedEvent` với routing key `media.uploaded` từ `media-service` tới queue đã bind [SH-OUTBOX-0052] | Major | Untested |
| 53 | `SH-OUTBOX-0053` | Broker trả Publisher Confirm NACK: KHÔNG gọi `MarkPublishedAsync`, ghi `MarkFailedAsync` và dừng batch chờ 5s thử lại [SH-OUTBOX-0053] | Critical | Untested |
| 54 | `SH-OUTBOX-0054` | Kiểm toán Senior QA: Cờ `mandatory: true` gặp routing key không có queue nào bind (`Basic.Return` unroutable) [SH-OUTBOX-0054] | Critical | Untested |
| 55 | `SH-OUTBOX-0055` | Thông điệp lỗi ngắn `< 1000` ký tự (120 ký tự) được truyền nguyên vẹn vào `MarkFailedAsync` [SH-OUTBOX-0055] | Major | Untested |
| 56 | `SH-OUTBOX-0056` | Biên chính xác thông điệp lỗi dài đúng `1000` ký tự không bị cắt thừa [SH-OUTBOX-0056] | Major | Untested |
| 57 | `SH-OUTBOX-0057` | Biên trên thông điệp lỗi dài `1001` ký tự được cắt gọn chính xác xuống `1000` ký tự (`ex.Message[..1000]`) [SH-OUTBOX-0057] | Critical | Untested |
| 58 | `SH-OUTBOX-0058` | Thông điệp lỗi cực dài `8000` ký tự chứa dump chi tiết vẫn bị kẹp an toàn ở `1000` ký tự [SH-OUTBOX-0058] | Minor | Untested |
| 59 | `SH-OUTBOX-0059` | Ngoại lệ có `ex.Message == ""` (chuỗi rỗng) không gây lỗi chỉ số cắt chuỗi [SH-OUTBOX-0059] | Minor | Untested |
| 60 | `SH-OUTBOX-0060` | Lỗi giữa batch tại phần tử thứ 5/20: 4 phần tử đầu đã `MarkPublished`, phần tử 5 `MarkFailed` và 15 phần tử sau giữ nguyên `Pending` [SH-OUTBOX-0060] | Critical | Untested |
| 61 | `SH-OUTBOX-0061` | Kiểm toán Senior QA (Cửa sổ At-Least-Once): `BasicPublishAsync` đã ACK nhưng `MarkPublishedAsync` ném lỗi SQL timeout [SH-OUTBOX-0061] | Critical | Untested |
| 62 | `SH-OUTBOX-0062` | Sự cố kép (Double Fault): `BasicPublishAsync` lỗi VÀ `MarkFailedAsync` cũng ném `SqlException` không làm sập tiến trình Host [SH-OUTBOX-0062] | Critical | Untested |
| 63 | `SH-OUTBOX-0063` | Tự phục hồi khi RabbitMQ chưa sẵn sàng lúc khởi động (`BrokerUnreachableException` -> retry mỗi 5s -> kết nối thành công) [SH-OUTBOX-0063] | Critical | Untested |
| 64 | `SH-OUTBOX-0064` | Tự kết nối lại sau khi RabbitMQ container khởi động lại đột ngột giữa phiên chạy [SH-OUTBOX-0064] | Critical | Untested |
| 65 | `SH-OUTBOX-0065` | Xử lý lỗi xung đột cấu hình exchange `406 PRECONDITION_FAILED` không làm chết `BackgroundService` [SH-OUTBOX-0065] | Major | Untested |
| 66 | `SH-OUTBOX-0066` | Tự phục hồi khi `FetchPendingAsync` ném lỗi kết nối SQL tạm thời [SH-OUTBOX-0066] | Major | Untested |
| 67 | `SH-OUTBOX-0067` | Tắt dịch vụ êm ái (`Graceful Shutdown`) khi `stoppingToken` hủy đúng lúc đang ngủ `IdleDelay` [SH-OUTBOX-0067] | Critical | Untested |
| 68 | `SH-OUTBOX-0068` | Tắt dịch vụ êm ái ngay trong thời gian chờ backoff 5 giây sau sự cố broker [SH-OUTBOX-0068] | Major | Untested |
| 69 | `SH-OUTBOX-0069` | Hủy `stoppingToken` ngay giữa lúc `BasicPublishAsync` đang chờ: KHÔNG đánh dấu sai `MarkFailedAsync` [SH-OUTBOX-0069] | Critical | Untested |
| 70 | `SH-OUTBOX-0070` | Kiểm toán Senior QA: `TaskCanceledException` nội bộ khi `stoppingToken` CHƯA hủy (timeout confirm kênh) [SH-OUTBOX-0070] | Major | Untested |
| 71 | `SH-OUTBOX-0071` | Không rò rỉ socket/channel qua 50 chu kỳ mất kết nối và kết nối lại liên tiếp [SH-OUTBOX-0071] | Major | Untested |
| 72 | `SH-OUTBOX-0072` | Kiểm thử hai replica Outbox Publisher chạy song song trên cùng bảng Outbox [SH-OUTBOX-0072] | Critical | Untested |
| 73 | `SH-OUTBOX-0073` | Kiểm toán hiện tượng chặn đầu hàng (Head-of-Line Blocking) khi bản ghi số 1 lỗi vĩnh viễn và chưa được lọc `AttemptCount` [SH-OUTBOX-0073] | Major | Untested |
| 74 | `SH-OUTBOX-0074` | Biên độ dài `RoutingKey` đúng 255 ký tự ASCII (giới hạn tối đa AMQP 0-9-1 `shortstr`) [SH-OUTBOX-0074] | Minor | Untested |
| 75 | `SH-OUTBOX-0075` | Xử lý `OutboxPendingMessage.MessageId` rỗng `""` kết hợp khôi phục SHA-256 phía consumer [SH-OUTBOX-0075] | Major | Untested |
| 76 | `SH-OUTBOX-0076` | Phát payload Outbox dung lượng lớn 256 KB có xác nhận Publisher Confirm [SH-OUTBOX-0076] | Minor | Untested |
| 77 | `SH-OUTBOX-0077` | Tính độc lập múi giờ máy chủ (`Asia/Ho_Chi_Minh` UTC+7) khi ghi `MarkPublishedAsync` [SH-OUTBOX-0077] | Minor | Untested |
| 78 | `SH-OUTBOX-0078` | Tái sử dụng duy nhất 1 `IConnection` và 1 `IChannel` xuyên suốt 60 chu kỳ quét rỗng liên tiếp [SH-OUTBOX-0078] | Major | Untested |
| 79 | `SH-OUTBOX-0079` | Tái sử dụng cùng 1 `IChannel` xuyên suốt 10 batch có dữ liệu liên tiếp (200 messages) [SH-OUTBOX-0079] | Major | Untested |
| 80 | `SH-OUTBOX-0080` | Chờ đầy đủ xác nhận broker khi RabbitMQ bị trễ phản hồi confirm ACK 800ms (mô phỏng áp lực đĩa/memory alarm nhẹ) [SH-OUTBOX-0080] | Major | Untested |
| 81 | `SH-OUTBOX-0081` | Phục hồi sau sự cố sập broker cho `BillingOutboxPublisher` (`billing-service`) với sự kiện `subscription.activated` [SH-OUTBOX-0081] | Major | Untested |
| 82 | `SH-OUTBOX-0082` | Khử trùng an toàn khi `BillingOutboxPublisher` phát lặp `subscription.activated` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0082] | Critical | Untested |
| 83 | `SH-OUTBOX-0083` | Phục hồi sau sự cố sập broker cho `CatalogOutboxPublisher` (`catalog-service`) với sự kiện `recipe.published` [SH-OUTBOX-0083] | Major | Untested |
| 84 | `SH-OUTBOX-0084` | Khử trùng an toàn khi `CatalogOutboxPublisher` phát lặp `recipe.published` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0084] | Critical | Untested |
| 85 | `SH-OUTBOX-0085` | Phục hồi sau sự cố sập broker cho `ContestOutboxPublisher` (`contest-service`) với sự kiện `contest.announced` [SH-OUTBOX-0085] | Major | Untested |
| 86 | `SH-OUTBOX-0086` | Khử trùng an toàn khi `ContestOutboxPublisher` phát lặp `contest.announced` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0086] | Critical | Untested |
| 87 | `SH-OUTBOX-0087` | Phục hồi sau sự cố sập broker cho `CommunityOutboxPublisher` (`community-service`) với sự kiện `feedback.submitted` [SH-OUTBOX-0087] | Major | Untested |
| 88 | `SH-OUTBOX-0088` | Khử trùng an toàn khi `CommunityOutboxPublisher` phát lặp `feedback.submitted` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0088] | Critical | Untested |
| 89 | `SH-OUTBOX-0089` | Phục hồi sau sự cố sập broker cho `MediaOutboxPublisher` (`media-service`) với sự kiện `media.uploaded` [SH-OUTBOX-0089] | Major | Untested |
| 90 | `SH-OUTBOX-0090` | Khử trùng an toàn khi `MediaOutboxPublisher` phát lặp `media.uploaded` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0090] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. SH-OUTBOX-0001 — `RabbitMqConnectionHelper.IsEnabled` mặc định trả về `true` khi vắng khóa `RabbitMQ:Enabled` [SH-OUTBOX-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0001 |
| 3 | **Tên kiểm thử** | `RabbitMqConnectionHelper.IsEnabled` mặc định trả về `true` khi vắng khóa `RabbitMQ:Enabled` [SH-OUTBOX-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: IConfiguration rỗng `{}`. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | IConfiguration rỗng `{}` |
| 8 | **Kết quả mong đợi** | `IsEnabled(config)` trả về `true` theo `GetValue("RabbitMQ:Enabled", true)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. SH-OUTBOX-0002 — `IsEnabled` trả về `true` khi cấu hình `RabbitMQ:Enabled = "true"` (không phân biệt hoa-thường) [SH-OUTBOX-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0002 |
| 3 | **Tên kiểm thử** | `IsEnabled` trả về `true` khi cấu hình `RabbitMQ:Enabled = "true"` (không phân biệt hoa-thường) [SH-OUTBOX-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: {"RabbitMQ:Enabled": "True"}. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | {"RabbitMQ:Enabled": "True"} |
| 8 | **Kết quả mong đợi** | `IsEnabled(config)` trả về `true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. SH-OUTBOX-0003 — `IsEnabled` trả về `false` khi cấu hình `RabbitMQ:Enabled = "false"` [SH-OUTBOX-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0003 |
| 3 | **Tên kiểm thử** | `IsEnabled` trả về `false` khi cấu hình `RabbitMQ:Enabled = "false"` [SH-OUTBOX-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: RabbitMqConnectionHelper.IsEnabled({"RabbitMQ:Enabled": "false"}). 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | RabbitMqConnectionHelper.IsEnabled({"RabbitMQ:Enabled": "false"}) |
| 8 | **Kết quả mong đợi** | `IsEnabled(config)` trả về `false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. SH-OUTBOX-0004 — `IsEnabled` nhận biến môi trường ghi đè `RabbitMQ__Enabled=false` trong Docker/TestHost [SH-OUTBOX-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0004 |
| 3 | **Tên kiểm thử** | `IsEnabled` nhận biến môi trường ghi đè `RabbitMQ__Enabled=false` trong Docker/TestHost [SH-OUTBOX-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: Env var `RabbitMQ__Enabled=false` đè lên `appsettings.json` (`true`). 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | Env var `RabbitMQ__Enabled=false` đè lên `appsettings.json` (`true`) |
| 8 | **Kết quả mong đợi** | `IsEnabled(config)` trả về `false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. SH-OUTBOX-0005 — `CreateFactory` ánh xạ đầy đủ 4 tham số `HostName`, `Port`, `UserName`, `Password` từ `IConfiguration` [SH-OUTBOX-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0005 |
| 3 | **Tên kiểm thử** | `CreateFactory` ánh xạ đầy đủ 4 tham số `HostName`, `Port`, `UserName`, `Password` từ `IConfiguration` [SH-OUTBOX-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: {"RabbitMQ:HostName":"rabbitmq","RabbitMQ:Port":"5672","RabbitMQ:UserName":"jt_app","RabbitMQ:Password":"<qa-secret>"}. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | {"RabbitMQ:HostName":"rabbitmq","RabbitMQ:Port":"5672","RabbitMQ:UserName":"jt_app","RabbitMQ:Password":"<qa-secret>"} |
| 8 | **Kết quả mong đợi** | `ConnectionFactory` có `HostName=="rabbitmq"`, `Port==5672`, `UserName=="jt_app"`, `Password=="<qa-secret>"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. SH-OUTBOX-0006 — `CreateFactory` dùng giá trị mặc định `HostName = "localhost"` khi khóa `RabbitMQ:HostName` bị khuyết (`null`) [SH-OUTBOX-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0006 |
| 3 | **Tên kiểm thử** | `CreateFactory` dùng giá trị mặc định `HostName = "localhost"` khi khóa `RabbitMQ:HostName` bị khuyết (`null`) [SH-OUTBOX-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: IConfiguration không có `RabbitMQ:HostName`. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | IConfiguration không có `RabbitMQ:HostName` |
| 8 | **Kết quả mong đợi** | `factory.HostName == "localhost"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. SH-OUTBOX-0007 — `CreateFactory` dùng cổng mặc định `Port = 5672` khi khóa `RabbitMQ:Port` bị khuyết [SH-OUTBOX-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0007 |
| 3 | **Tên kiểm thử** | `CreateFactory` dùng cổng mặc định `Port = 5672` khi khóa `RabbitMQ:Port` bị khuyết [SH-OUTBOX-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: IConfiguration không có `RabbitMQ:Port`. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | IConfiguration không có `RabbitMQ:Port` |
| 8 | **Kết quả mong đợi** | `factory.Port == 5672`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. SH-OUTBOX-0008 — `CreateFactory` nhận cổng AMQP tùy chỉnh `RabbitMQ:Port = "5673"` cho container test song song [SH-OUTBOX-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0008 |
| 3 | **Tên kiểm thử** | `CreateFactory` nhận cổng AMQP tùy chỉnh `RabbitMQ:Port = "5673"` cho container test song song [SH-OUTBOX-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: {"RabbitMQ:Port":"5673"}. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | {"RabbitMQ:Port":"5673"} |
| 8 | **Kết quả mong đợi** | `factory.Port == 5673`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. SH-OUTBOX-0009 — Kiểm toán bảo mật: `CreateFactory` gán `UserName = ""` (chuỗi rỗng, KHÔNG dùng `"guest"` ngầm) khi thiếu cấu hình [SH-OUTBOX-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0009 |
| 3 | **Tên kiểm thử** | Kiểm toán bảo mật: `CreateFactory` gán `UserName = ""` (chuỗi rỗng, KHÔNG dùng `"guest"` ngầm) khi thiếu cấu hình [SH-OUTBOX-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: IConfiguration không có `RabbitMQ:UserName`. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | IConfiguration không có `RabbitMQ:UserName` |
| 8 | **Kết quả mong đợi** | `factory.UserName == string.Empty` (không tự động nhồi tài khoản mặc định `guest`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. SH-OUTBOX-0010 — Kiểm toán bảo mật: `CreateFactory` gán `Password = ""` (chuỗi rỗng, KHÔNG dùng `"guest"` ngầm) khi thiếu cấu hình [SH-OUTBOX-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0010 |
| 3 | **Tên kiểm thử** | Kiểm toán bảo mật: `CreateFactory` gán `Password = ""` (chuỗi rỗng, KHÔNG dùng `"guest"` ngầm) khi thiếu cấu hình [SH-OUTBOX-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: IConfiguration không có `RabbitMQ:Password`. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | IConfiguration không có `RabbitMQ:Password` |
| 8 | **Kết quả mong đợi** | `factory.Password == string.Empty`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. SH-OUTBOX-0011 — Hợp đồng positional record `OutboxPendingMessage(long PersistenceKey, string MessageId, string RoutingKey, string Payload)` [SH-OUTBOX-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0011 |
| 3 | **Tên kiểm thử** | Hợp đồng positional record `OutboxPendingMessage(long PersistenceKey, string MessageId, string RoutingKey, string Payload)` [SH-OUTBOX-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: OutboxPendingMessage(101L, 'msg-101', 'recipe.published', '{"recipeId":501}'). 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | OutboxPendingMessage(101L, 'msg-101', 'recipe.published', '{"recipeId":501}') |
| 8 | **Kết quả mong đợi** | Bất biến (immutable), hỗ trợ so sánh giá trị `==`, deconstruct đủ 4 trường đúng thứ tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. SH-OUTBOX-0012 — Hỗ trợ khóa chính 64-bit `PersistenceKey = long.MaxValue` trên `OutboxPendingMessage` [SH-OUTBOX-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0012 |
| 3 | **Tên kiểm thử** | Hỗ trợ khóa chính 64-bit `PersistenceKey = long.MaxValue` trên `OutboxPendingMessage` [SH-OUTBOX-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: PersistenceKey = 9223372036854775807L. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | PersistenceKey = 9223372036854775807L |
| 8 | **Kết quả mong đợi** | Không bị tràn số `Int32`; truyền nguyên vẹn `long` xuống `MarkPublishedAsync` và `MarkFailedAsync`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. SH-OUTBOX-0013 — Khởi tạo cấu hình Outbox Publisher riêng cho `billing-service` (`ProducerName` phân biệt) [SH-OUTBOX-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0013 |
| 3 | **Tên kiểm thử** | Khởi tạo cấu hình Outbox Publisher riêng cho `billing-service` (`ProducerName` phân biệt) [SH-OUTBOX-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: BillingOutboxPublisher với cấu hình RabbitMQ QA. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | BillingOutboxPublisher với cấu hình RabbitMQ QA |
| 8 | **Kết quả mong đợi** | `ProducerName` định danh đúng dịch vụ Billing trên header `x-producer` và `BasicProperties.AppId`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. SH-OUTBOX-0014 — Khởi tạo cấu hình Outbox Publisher riêng cho `catalog-service` [SH-OUTBOX-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0014 |
| 3 | **Tên kiểm thử** | Khởi tạo cấu hình Outbox Publisher riêng cho `catalog-service` [SH-OUTBOX-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: CatalogOutboxPublisher với cấu hình RabbitMQ QA. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | CatalogOutboxPublisher với cấu hình RabbitMQ QA |
| 8 | **Kết quả mong đợi** | `ProducerName` định danh đúng dịch vụ Catalog. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. SH-OUTBOX-0015 — Khởi tạo cấu hình Outbox Publisher riêng cho `contest-service` [SH-OUTBOX-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0015 |
| 3 | **Tên kiểm thử** | Khởi tạo cấu hình Outbox Publisher riêng cho `contest-service` [SH-OUTBOX-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: ContestOutboxPublisher với cấu hình RabbitMQ QA. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | ContestOutboxPublisher với cấu hình RabbitMQ QA |
| 8 | **Kết quả mong đợi** | `ProducerName` định danh đúng dịch vụ Contest. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. SH-OUTBOX-0016 — Khởi tạo cấu hình Outbox Publisher riêng cho `community-service` [SH-OUTBOX-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0016 |
| 3 | **Tên kiểm thử** | Khởi tạo cấu hình Outbox Publisher riêng cho `community-service` [SH-OUTBOX-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: CommunityOutboxPublisher với cấu hình RabbitMQ QA. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | CommunityOutboxPublisher với cấu hình RabbitMQ QA |
| 8 | **Kết quả mong đợi** | `ProducerName` định danh đúng dịch vụ Community. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. SH-OUTBOX-0017 — Khởi tạo cấu hình Outbox Publisher riêng cho `media-service` [SH-OUTBOX-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0017 |
| 3 | **Tên kiểm thử** | Khởi tạo cấu hình Outbox Publisher riêng cho `media-service` [SH-OUTBOX-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: MediaOutboxPublisher với cấu hình RabbitMQ QA. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | MediaOutboxPublisher với cấu hình RabbitMQ QA |
| 8 | **Kết quả mong đợi** | `ProducerName` định danh đúng dịch vụ Media. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. SH-OUTBOX-0018 — Fail-fast khi cấu hình sai kiểu boolean `RabbitMQ:Enabled = "invalid_bool"` [SH-OUTBOX-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0018 |
| 3 | **Tên kiểm thử** | Fail-fast khi cấu hình sai kiểu boolean `RabbitMQ:Enabled = "invalid_bool"` [SH-OUTBOX-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: {"RabbitMQ:Enabled":"invalid_bool"}. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | {"RabbitMQ:Enabled":"invalid_bool"} |
| 8 | **Kết quả mong đợi** | `ConfigurationBinder.GetValue<bool>` ném `InvalidOperationException` có `FormatException` ngay khi kiểm tra cấu hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. SH-OUTBOX-0019 — Fail-fast khi cấu hình sai kiểu số nguyên `RabbitMQ:Port = "not_a_port"` [SH-OUTBOX-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0019 |
| 3 | **Tên kiểm thử** | Fail-fast khi cấu hình sai kiểu số nguyên `RabbitMQ:Port = "not_a_port"` [SH-OUTBOX-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: {"RabbitMQ:Port":"not_a_port"}. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | {"RabbitMQ:Port":"not_a_port"} |
| 8 | **Kết quả mong đợi** | `CreateFactory` ném `InvalidOperationException` ngay lập tức thay vì âm thầm kết nối sai cổng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. SH-OUTBOX-0020 — Kiểm toán toán tử `??` khi `RabbitMQ:HostName = ""` (chuỗi rỗng tường minh khác `null`) [SH-OUTBOX-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0020 |
| 3 | **Tên kiểm thử** | Kiểm toán toán tử `??` khi `RabbitMQ:HostName = ""` (chuỗi rỗng tường minh khác `null`) [SH-OUTBOX-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: {"RabbitMQ:HostName":""}. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | {"RabbitMQ:HostName":""} |
| 8 | **Kết quả mong đợi** | `configuration["RabbitMQ:HostName"]` trả `""` (không null) nên toán tử `?? "localhost"` giữ nguyên `HostName == ""`; ghi nhận lưu ý cấu hình `.env` rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. SH-OUTBOX-0021 — Tính độc lập giữa hai lần gọi `CreateFactory` liên tiếp trên hai `IConfiguration` khác nhau [SH-OUTBOX-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0021 |
| 3 | **Tên kiểm thử** | Tính độc lập giữa hai lần gọi `CreateFactory` liên tiếp trên hai `IConfiguration` khác nhau [SH-OUTBOX-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: Config A (`host-a:5672`) vs Config B (`host-b:5673`). 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | Config A (`host-a:5672`) vs Config B (`host-b:5673`) |
| 8 | **Kết quả mong đợi** | Trả về 2 thực thể `ConnectionFactory` tách biệt hoàn toàn, không chia sẻ trạng thái tĩnh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. SH-OUTBOX-0022 — `RabbitMqOutboxPublisherBase.ExecuteAsync` thoát êm ái ngay khi `RabbitMQ:Enabled = false` [SH-OUTBOX-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0022 |
| 3 | **Tên kiểm thử** | `RabbitMqOutboxPublisherBase.ExecuteAsync` thoát êm ái ngay khi `RabbitMQ:Enabled = false` [SH-OUTBOX-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng hợp đồng cấu hình kết nối RabbitMQ dùng chung và vòng đời khởi tạo Outbox Publisher. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Thiết lập đối tượng cấu hình / thực thể kiểm thử với dữ liệu: OutboxPublisher host config: {"RabbitMQ:Enabled":"false"}. 2) Gọi phương thức mục tiêu trên `RabbitMqConnectionHelper` hoặc `RabbitMqOutboxPublisherBase`. 3) Kiểm tra thuộc tính kết quả, log ghi nhận và hành vi mạng. |
| 7 | **Dữ liệu để kiểm thử** | OutboxPublisher host config: {"RabbitMQ:Enabled":"false"} |
| 8 | **Kết quả mong đợi** | Ghi log Information `"RabbitMQ is disabled; outbox publisher {Producer} will not run."`, hoàn tất `Task` và phát sinh **0** kết nối TCP tới cổng 5672. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Messaging/RabbitMqConnectionHelper.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. SH-OUTBOX-0023 — Kênh gửi bật bắt buộc `publisherConfirmationsEnabled: true` và `publisherConfirmationTrackingEnabled: true` [SH-OUTBOX-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0023 |
| 3 | **Tên kiểm thử** | Kênh gửi bật bắt buộc `publisherConfirmationsEnabled: true` và `publisherConfirmationTrackingEnabled: true` [SH-OUTBOX-0023] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `CreateChannelAsync` trên `RabbitMqOutboxPublisherBase` kích hoạt cơ chế broker ACK/NACK trước khi đánh dấu SQL đã gửi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: CreateChannelOptions inspected via channel spy. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | CreateChannelOptions inspected via channel spy |
| 8 | **Kết quả mong đợi** | `CreateChannelOptions` có cả `PublisherConfirmationsEnabled == true` và `PublisherConfirmationTrackingEnabled == true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. SH-OUTBOX-0024 — Khai báo idempotent exchange `jamesthew.events` kiểu `topic`, `durable: true`, `autoDelete: false` [SH-OUTBOX-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0024 |
| 3 | **Tên kiểm thử** | Khai báo idempotent exchange `jamesthew.events` kiểu `topic`, `durable: true`, `autoDelete: false` [SH-OUTBOX-0024] |
| 4 | **Mô tả kiểm thử** | Xác minh cấu trúc topology exchange chuẩn hệ thống khi worker kết nối thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: ExchangeName = 'jamesthew.events'. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | ExchangeName = 'jamesthew.events' |
| 8 | **Kết quả mong đợi** | Gọi `ExchangeDeclareAsync("jamesthew.events", ExchangeType.Topic, durable: true, autoDelete: false)` trước khi lặp batch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. SH-OUTBOX-0025 — Luồng chuẩn phát 1 message Outbox: gửi với `mandatory: true`, chờ broker ACK rồi mới gọi `MarkPublishedAsync` [SH-OUTBOX-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0025 |
| 3 | **Tên kiểm thử** | Luồng chuẩn phát 1 message Outbox: gửi với `mandatory: true`, chờ broker ACK rồi mới gọi `MarkPublishedAsync` [SH-OUTBOX-0025] |
| 4 | **Mô tả kiểm thử** | Xác minh trình tự nguyên tử giữa publish có xác nhận và cập nhật trạng thái SQL Outbox. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: OutboxPendingMessage(101, 'msg-101', 'recipe.published', '{"RecipeId":501}') with bound consumer queue. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | OutboxPendingMessage(101, 'msg-101', 'recipe.published', '{"RecipeId":501}') with bound consumer queue |
| 8 | **Kết quả mong đợi** | Message tới queue đích, broker trả confirm ACK, sau đó `MarkPublishedAsync(sp, 101, utcNow, ct)` được gọi đúng 1 lần; `MarkFailedAsync` không được gọi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. SH-OUTBOX-0026 — Thuộc tính AMQP `BasicProperties.ContentType` luôn đặt `"application/json"` [SH-OUTBOX-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0026 |
| 3 | **Tên kiểm thử** | Thuộc tính AMQP `BasicProperties.ContentType` luôn đặt `"application/json"` [SH-OUTBOX-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra metadata MIME type trên message phát ra từ `PublishBatchAsync`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: Pending message routingKey='tip.published'. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | Pending message routingKey='tip.published' |
| 8 | **Kết quả mong đợi** | Consumer nhận message có `BasicProperties.ContentType == "application/json"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. SH-OUTBOX-0027 — Thuộc tính AMQP `BasicProperties.DeliveryMode` luôn đặt `DeliveryModes.Persistent` (`2`) [SH-OUTBOX-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0027 |
| 3 | **Tên kiểm thử** | Thuộc tính AMQP `BasicProperties.DeliveryMode` luôn đặt `DeliveryModes.Persistent` (`2`) [SH-OUTBOX-0027] |
| 4 | **Mô tả kiểm thử** | Đảm bảo message được RabbitMQ ghi bền vững xuống đĩa không mất khi broker khởi động lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: Pending message routingKey='subscription.activated'. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | Pending message routingKey='subscription.activated' |
| 8 | **Kết quả mong đợi** | `BasicProperties.DeliveryMode == DeliveryModes.Persistent` (giá trị byte `2`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. SH-OUTBOX-0028 — Ánh xạ chính xác `OutboxPendingMessage.MessageId` sang `BasicProperties.MessageId` [SH-OUTBOX-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0028 |
| 3 | **Tên kiểm thử** | Ánh xạ chính xác `OutboxPendingMessage.MessageId` sang `BasicProperties.MessageId` [SH-OUTBOX-0028] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khóa chống trùng lặp truyền nguyên vẹn tới `ResolveEventId` phía consumer. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: MessageId = '7f9c2d10-1111-4222-8333-444455556666'. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | MessageId = '7f9c2d10-1111-4222-8333-444455556666' |
| 8 | **Kết quả mong đợi** | `BasicProperties.MessageId == "7f9c2d10-1111-4222-8333-444455556666"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. SH-OUTBOX-0029 — Ánh xạ `OutboxPendingMessage.RoutingKey` sang `BasicProperties.Type` [SH-OUTBOX-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0029 |
| 3 | **Tên kiểm thử** | Ánh xạ `OutboxPendingMessage.RoutingKey` sang `BasicProperties.Type` [SH-OUTBOX-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra trường `Type` chuẩn AMQP lưu loại sự kiện gốc (hỗ trợ truy vết ngay cả khi message bị dead-letter hoặc retry). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: RoutingKey = 'contest.announced'. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey = 'contest.announced' |
| 8 | **Kết quả mong đợi** | `BasicProperties.Type == "contest.announced"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. SH-OUTBOX-0030 — Ánh xạ `ProducerName` của lớp con sang `BasicProperties.AppId` [SH-OUTBOX-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0030 |
| 3 | **Tên kiểm thử** | Ánh xạ `ProducerName` của lớp con sang `BasicProperties.AppId` [SH-OUTBOX-0030] |
| 4 | **Mô tả kiểm thử** | Đảm bảo khả năng truy xuất nguồn phát sự kiện trên RabbitMQ Management / DLQ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: ProducerName = 'catalog-service'. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | ProducerName = 'catalog-service' |
| 8 | **Kết quả mong đợi** | `BasicProperties.AppId == "catalog-service"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. SH-OUTBOX-0031 — Đính kèm header chuẩn `x-schema-version = 1` (`MessagingConstants.DefaultSchemaVersion`) [SH-OUTBOX-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0031 |
| 3 | **Tên kiểm thử** | Đính kèm header chuẩn `x-schema-version = 1` (`MessagingConstants.DefaultSchemaVersion`) [SH-OUTBOX-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra giá trị header phiên bản schema trên mọi message phát ra. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: Header key `x-schema-version`. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | Header key `x-schema-version` |
| 8 | **Kết quả mong đợi** | `Headers["x-schema-version"]` có giá trị số nguyên `1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. SH-OUTBOX-0032 — Đính kèm header chuẩn `x-event-type` trùng khớp `OutboxPendingMessage.RoutingKey` [SH-OUTBOX-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0032 |
| 3 | **Tên kiểm thử** | Đính kèm header chuẩn `x-event-type` trùng khớp `OutboxPendingMessage.RoutingKey` [SH-OUTBOX-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra header `x-event-type` phục vụ định tuyến và quan sát tập trung. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: RoutingKey = 'feedback.submitted'. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey = 'feedback.submitted' |
| 8 | **Kết quả mong đợi** | `Headers["x-event-type"]` giải mã UTF-8 bằng `"feedback.submitted"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. SH-OUTBOX-0033 — Đính kèm header chuẩn `x-producer` trùng khớp `ProducerName` [SH-OUTBOX-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0033 |
| 3 | **Tên kiểm thử** | Đính kèm header chuẩn `x-producer` trùng khớp `ProducerName` [SH-OUTBOX-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra header `x-producer` nhận diện microservice phát sự kiện. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: ProducerName = 'community-service'. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | ProducerName = 'community-service' |
| 8 | **Kết quả mong đợi** | `Headers["x-producer"]` giải mã UTF-8 bằng `"community-service"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. SH-OUTBOX-0034 — Mốc thời gian `publishedAtUtc` truyền vào `MarkPublishedAsync` luôn ở chuẩn UTC (`DateTimeKind.Utc`) [SH-OUTBOX-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0034 |
| 3 | **Tên kiểm thử** | Mốc thời gian `publishedAtUtc` truyền vào `MarkPublishedAsync` luôn ở chuẩn UTC (`DateTimeKind.Utc`) [SH-OUTBOX-0034] |
| 4 | **Mô tả kiểm thử** | Đảm bảo cột `PublishedAtUtc` trong bảng Outbox không bị lệch giờ địa phương của máy chủ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: Capture `publishedAtUtc` argument in `MarkPublishedAsync`. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | Capture `publishedAtUtc` argument in `MarkPublishedAsync` |
| 8 | **Kết quả mong đợi** | `publishedAtUtc.Kind == DateTimeKind.Utc` và nằm trong khoảng `[beforePublishUtc, afterPublishUtc]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. SH-OUTBOX-0035 — Vòng đời `AsyncServiceScope`: tạo mới và `DisposeAsync` đúng 1 scope cho mỗi lần gọi `PublishBatchAsync` [SH-OUTBOX-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0035 |
| 3 | **Tên kiểm thử** | Vòng đời `AsyncServiceScope`: tạo mới và `DisposeAsync` đúng 1 scope cho mỗi lần gọi `PublishBatchAsync` [SH-OUTBOX-0035] |
| 4 | **Mô tả kiểm thử** | Ngăn chặn rò rỉ bộ nhớ `DbContext` change tracker trong `BackgroundService` chạy dài ngày. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: 10 consecutive `PublishBatchAsync` cycles with spy `IServiceScopeFactory`. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | 10 consecutive `PublishBatchAsync` cycles with spy `IServiceScopeFactory` |
| 8 | **Kết quả mong đợi** | Mỗi chu kỳ tạo đúng 1 `AsyncServiceScope` riêng và gọi `DisposeAsync` ngay khi kết thúc chu kỳ đó. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. SH-OUTBOX-0036 — Khi hàng đợi Outbox rỗng (`0` dòng chờ), worker nghỉ đúng `IdleDelay` (mặc định `1 giây`) và không phát message rác [SH-OUTBOX-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0036 |
| 3 | **Tên kiểm thử** | Khi hàng đợi Outbox rỗng (`0` dòng chờ), worker nghỉ đúng `IdleDelay` (mặc định `1 giây`) và không phát message rác [SH-OUTBOX-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra nhánh `if (publishedCount == 0) await Task.Delay(IdleDelay, stoppingToken)`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: FetchPendingAsync trả danh sách rỗng `[]`. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | FetchPendingAsync trả danh sách rỗng `[]` |
| 8 | **Kết quả mong đợi** | `PublishBatchAsync` trả về `0`; 0 lệnh `BasicPublishAsync`; vòng lặp chờ `IdleDelay` (`1000ms`) trước lần quét kế tiếp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. SH-OUTBOX-0037 — Xả nhanh không nghỉ (`0ms IdleDelay`) khi batch trả về đủ `BatchSize` mặc định `20` bản ghi [SH-OUTBOX-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0037 |
| 3 | **Tên kiểm thử** | Xả nhanh không nghỉ (`0ms IdleDelay`) khi batch trả về đủ `BatchSize` mặc định `20` bản ghi [SH-OUTBOX-0037] |
| 4 | **Mô tả kiểm thử** | Xác minh khi `publishedCount > 0`, worker lập tức quét batch tiếp theo mà KHÔNG ngủ `IdleDelay`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: 20 pending messages in SQL Outbox. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | 20 pending messages in SQL Outbox |
| 8 | **Kết quả mong đợi** | `FetchPendingAsync` nhận `batchSize == 20`, phát đủ 20 message và chuyển ngay sang chu kỳ kế tiếp không tốn 1 giây chờ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. SH-OUTBOX-0038 — Xả tồn đọng lớn 55 bản ghi qua 3 batch liên tiếp (`20 + 20 + 15`) rồi mới nghỉ ở chu kỳ thứ 4 (`0`) [SH-OUTBOX-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0038 |
| 3 | **Tên kiểm thử** | Xả tồn đọng lớn 55 bản ghi qua 3 batch liên tiếp (`20 + 20 + 15`) rồi mới nghỉ ở chu kỳ thứ 4 (`0`) [SH-OUTBOX-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng khả năng bắt kịp tải cao (burst backlog draining) của `RabbitMqOutboxPublisherBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: 55 pending rows seeded in Outbox repository. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | 55 pending rows seeded in Outbox repository |
| 8 | **Kết quả mong đợi** | 3 vòng đầu xử lý lần lượt `20`, `20`, `15` dòng không nghỉ `IdleDelay`; vòng thứ 4 trả `0` và bắt đầu ngủ `IdleDelay`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. SH-OUTBOX-0039 — Lớp con ghi đè `virtual BatchSize = 50` và `virtual IdleDelay = 250ms` được lớp cơ sở tôn trọng [SH-OUTBOX-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0039 |
| 3 | **Tên kiểm thử** | Lớp con ghi đè `virtual BatchSize = 50` và `virtual IdleDelay = 250ms` được lớp cơ sở tôn trọng [SH-OUTBOX-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tính mở rộng đa hình của hai thuộc tính `protected virtual BatchSize` và `IdleDelay`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: Custom subclass overriding `BatchSize => 50`, `IdleDelay => TimeSpan.FromMilliseconds(250)`. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | Custom subclass overriding `BatchSize => 50`, `IdleDelay => TimeSpan.FromMilliseconds(250)` |
| 8 | **Kết quả mong đợi** | `FetchPendingAsync` được truyền tham số `batchSize = 50` và chu kỳ rỗng nghỉ `250ms`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. SH-OUTBOX-0040 — Phát hỗn hợp 11 loại sự kiện khác nhau trong cùng một batch 11 dòng không trộn lẫn metadata [SH-OUTBOX-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0040 |
| 3 | **Tên kiểm thử** | Phát hỗn hợp 11 loại sự kiện khác nhau trong cùng một batch 11 dòng không trộn lẫn metadata [SH-OUTBOX-0040] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `BasicProperties` được khởi tạo mới độc lập trong mỗi bước lặp `foreach`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: 11 OutboxPendingMessage tương ứng 11 `MessagingConstants.RoutingKeys`. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | 11 OutboxPendingMessage tương ứng 11 `MessagingConstants.RoutingKeys` |
| 8 | **Kết quả mong đợi** | Mỗi message tới broker mang đúng `MessageId`, `RoutingKey`, `Type` và `x-event-type` riêng của dòng đó. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. SH-OUTBOX-0041 — Bảo toàn tuyệt đối byte UTF-8 tiếng Việt và ký hiệu tiền tệ/nhiệt độ trong `Payload` khi gửi qua `BasicPublishAsync` [SH-OUTBOX-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0041 |
| 3 | **Tên kiểm thử** | Bảo toàn tuyệt đối byte UTF-8 tiếng Việt và ký hiệu tiền tệ/nhiệt độ trong `Payload` khi gửi qua `BasicPublishAsync` [SH-OUTBOX-0041] |
| 4 | **Mô tả kiểm thử** | Xác minh `Encoding.UTF8.GetBytes(message.Payload)` không làm hỏng ký tự đa byte. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: Payload = `{"Title":"Súp Bào Ngư Vi Cá 88°C","Note":"Phục vụ nóng"}`. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | Payload = `{"Title":"Súp Bào Ngư Vi Cá 88°C","Note":"Phục vụ nóng"}` |
| 8 | **Kết quả mong đợi** | Consumer nhận mảng byte giải mã UTF-8 khớp 100% từng ký tự với `OutboxPendingMessage.Payload`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. SH-OUTBOX-0042 — Bảo toàn thứ tự phát tuần tự (FIFO) cho chuỗi sự kiện cùng thực thể trong một batch (`101 -> 102 -> 103`) [SH-OUTBOX-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0042 |
| 3 | **Tên kiểm thử** | Bảo toàn thứ tự phát tuần tự (FIFO) cho chuỗi sự kiện cùng thực thể trong một batch (`101 -> 102 -> 103`) [SH-OUTBOX-0042] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `SubscriptionActivated` được phát và xác nhận trước `SubscriptionExpired` của cùng hội viên. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness cho `RabbitMqOutboxPublisherBase` với dữ liệu: Ordered list `[Key=101 (activated), Key=102 (renewed), Key=103 (expired)]`. 2) Thực thi chu kỳ xuất bản Outbox qua broker thực/spy. 3) Kiểm tra gói tin AMQP, trạng thái xác nhận và lời gọi callback lưu trữ. |
| 7 | **Dữ liệu để kiểm thử** | Ordered list `[Key=101 (activated), Key=102 (renewed), Key=103 (expired)]` |
| 8 | **Kết quả mong đợi** | Broker nhận và xác nhận đúng thứ tự `101 -> 102 -> 103`; `MarkPublishedAsync` cũng được gọi theo đúng thứ tự này. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. SH-OUTBOX-0043 — Phát thành công sự kiện `SubscriptionActivatedEvent` với routing key `subscription.activated` từ `billing-service` tới queue đã bind [SH-OUTBOX-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0043 |
| 3 | **Tên kiểm thử** | Phát thành công sự kiện `SubscriptionActivatedEvent` với routing key `subscription.activated` từ `billing-service` tới queue đã bind [SH-OUTBOX-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tích hợp từ `IntegrationEventSerializer.SerializePayload` -> `OutboxPendingMessage` -> `RabbitMqOutboxPublisherBase` trên exchange `jamesthew.events`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Bind một hàng đợi kiểm thử bền vững vào `jamesthew.events` với khóa `subscription.activated`. 2) Đưa 1 `OutboxPendingMessage` chứa JSON `SubscriptionActivatedEvent` từ `billing-service` vào danh sách chờ và chạy `PublishBatchAsync`. 3) Đọc message từ queue và kiểm tra `BasicProperties` cùng khả năng `Deserialize`. |
| 7 | **Dữ liệu để kiểm thử** | Producer=billing-service; RoutingKey=subscription.activated; DTO=SubscriptionActivatedEvent |
| 8 | **Kết quả mong đợi** | Message định tuyến chính xác tới queue, `MarkPublishedAsync` hoàn tất, và `IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>` khôi phục nguyên vẹn DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. SH-OUTBOX-0044 — Phát thành công sự kiện `SubscriptionExpiredEvent` với routing key `subscription.expired` từ `billing-service` tới queue đã bind [SH-OUTBOX-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0044 |
| 3 | **Tên kiểm thử** | Phát thành công sự kiện `SubscriptionExpiredEvent` với routing key `subscription.expired` từ `billing-service` tới queue đã bind [SH-OUTBOX-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tích hợp từ `IntegrationEventSerializer.SerializePayload` -> `OutboxPendingMessage` -> `RabbitMqOutboxPublisherBase` trên exchange `jamesthew.events`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Bind một hàng đợi kiểm thử bền vững vào `jamesthew.events` với khóa `subscription.expired`. 2) Đưa 1 `OutboxPendingMessage` chứa JSON `SubscriptionExpiredEvent` từ `billing-service` vào danh sách chờ và chạy `PublishBatchAsync`. 3) Đọc message từ queue và kiểm tra `BasicProperties` cùng khả năng `Deserialize`. |
| 7 | **Dữ liệu để kiểm thử** | Producer=billing-service; RoutingKey=subscription.expired; DTO=SubscriptionExpiredEvent |
| 8 | **Kết quả mong đợi** | Message định tuyến chính xác tới queue, `MarkPublishedAsync` hoàn tất, và `IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>` khôi phục nguyên vẹn DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. SH-OUTBOX-0045 — Phát thành công sự kiện `RecipePublishedEvent` với routing key `recipe.published` từ `catalog-service` tới queue đã bind [SH-OUTBOX-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0045 |
| 3 | **Tên kiểm thử** | Phát thành công sự kiện `RecipePublishedEvent` với routing key `recipe.published` từ `catalog-service` tới queue đã bind [SH-OUTBOX-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tích hợp từ `IntegrationEventSerializer.SerializePayload` -> `OutboxPendingMessage` -> `RabbitMqOutboxPublisherBase` trên exchange `jamesthew.events`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Bind một hàng đợi kiểm thử bền vững vào `jamesthew.events` với khóa `recipe.published`. 2) Đưa 1 `OutboxPendingMessage` chứa JSON `RecipePublishedEvent` từ `catalog-service` vào danh sách chờ và chạy `PublishBatchAsync`. 3) Đọc message từ queue và kiểm tra `BasicProperties` cùng khả năng `Deserialize`. |
| 7 | **Dữ liệu để kiểm thử** | Producer=catalog-service; RoutingKey=recipe.published; DTO=RecipePublishedEvent |
| 8 | **Kết quả mong đợi** | Message định tuyến chính xác tới queue, `MarkPublishedAsync` hoàn tất, và `IntegrationEventSerializer.Deserialize<RecipePublishedEvent>` khôi phục nguyên vẹn DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. SH-OUTBOX-0046 — Phát thành công sự kiện `TipPublishedEvent` với routing key `tip.published` từ `catalog-service` tới queue đã bind [SH-OUTBOX-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0046 |
| 3 | **Tên kiểm thử** | Phát thành công sự kiện `TipPublishedEvent` với routing key `tip.published` từ `catalog-service` tới queue đã bind [SH-OUTBOX-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tích hợp từ `IntegrationEventSerializer.SerializePayload` -> `OutboxPendingMessage` -> `RabbitMqOutboxPublisherBase` trên exchange `jamesthew.events`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Bind một hàng đợi kiểm thử bền vững vào `jamesthew.events` với khóa `tip.published`. 2) Đưa 1 `OutboxPendingMessage` chứa JSON `TipPublishedEvent` từ `catalog-service` vào danh sách chờ và chạy `PublishBatchAsync`. 3) Đọc message từ queue và kiểm tra `BasicProperties` cùng khả năng `Deserialize`. |
| 7 | **Dữ liệu để kiểm thử** | Producer=catalog-service; RoutingKey=tip.published; DTO=TipPublishedEvent |
| 8 | **Kết quả mong đợi** | Message định tuyến chính xác tới queue, `MarkPublishedAsync` hoàn tất, và `IntegrationEventSerializer.Deserialize<TipPublishedEvent>` khôi phục nguyên vẹn DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. SH-OUTBOX-0047 — Phát thành công sự kiện `ContestCreatedEvent` với routing key `contest.created` từ `contest-service` tới queue đã bind [SH-OUTBOX-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0047 |
| 3 | **Tên kiểm thử** | Phát thành công sự kiện `ContestCreatedEvent` với routing key `contest.created` từ `contest-service` tới queue đã bind [SH-OUTBOX-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tích hợp từ `IntegrationEventSerializer.SerializePayload` -> `OutboxPendingMessage` -> `RabbitMqOutboxPublisherBase` trên exchange `jamesthew.events`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Bind một hàng đợi kiểm thử bền vững vào `jamesthew.events` với khóa `contest.created`. 2) Đưa 1 `OutboxPendingMessage` chứa JSON `ContestCreatedEvent` từ `contest-service` vào danh sách chờ và chạy `PublishBatchAsync`. 3) Đọc message từ queue và kiểm tra `BasicProperties` cùng khả năng `Deserialize`. |
| 7 | **Dữ liệu để kiểm thử** | Producer=contest-service; RoutingKey=contest.created; DTO=ContestCreatedEvent |
| 8 | **Kết quả mong đợi** | Message định tuyến chính xác tới queue, `MarkPublishedAsync` hoàn tất, và `IntegrationEventSerializer.Deserialize<ContestCreatedEvent>` khôi phục nguyên vẹn DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. SH-OUTBOX-0048 — Phát thành công sự kiện `ContestWinnerAnnouncedEvent` với routing key `contest.announced` từ `contest-service` tới queue đã bind [SH-OUTBOX-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0048 |
| 3 | **Tên kiểm thử** | Phát thành công sự kiện `ContestWinnerAnnouncedEvent` với routing key `contest.announced` từ `contest-service` tới queue đã bind [SH-OUTBOX-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tích hợp từ `IntegrationEventSerializer.SerializePayload` -> `OutboxPendingMessage` -> `RabbitMqOutboxPublisherBase` trên exchange `jamesthew.events`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Bind một hàng đợi kiểm thử bền vững vào `jamesthew.events` với khóa `contest.announced`. 2) Đưa 1 `OutboxPendingMessage` chứa JSON `ContestWinnerAnnouncedEvent` từ `contest-service` vào danh sách chờ và chạy `PublishBatchAsync`. 3) Đọc message từ queue và kiểm tra `BasicProperties` cùng khả năng `Deserialize`. |
| 7 | **Dữ liệu để kiểm thử** | Producer=contest-service; RoutingKey=contest.announced; DTO=ContestWinnerAnnouncedEvent |
| 8 | **Kết quả mong đợi** | Message định tuyến chính xác tới queue, `MarkPublishedAsync` hoàn tất, và `IntegrationEventSerializer.Deserialize<ContestWinnerAnnouncedEvent>` khôi phục nguyên vẹn DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. SH-OUTBOX-0049 — Phát thành công sự kiện `ContestVoteCastedEvent` với routing key `contest.vote.casted` từ `contest-service` tới queue đã bind [SH-OUTBOX-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0049 |
| 3 | **Tên kiểm thử** | Phát thành công sự kiện `ContestVoteCastedEvent` với routing key `contest.vote.casted` từ `contest-service` tới queue đã bind [SH-OUTBOX-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tích hợp từ `IntegrationEventSerializer.SerializePayload` -> `OutboxPendingMessage` -> `RabbitMqOutboxPublisherBase` trên exchange `jamesthew.events`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Bind một hàng đợi kiểm thử bền vững vào `jamesthew.events` với khóa `contest.vote.casted`. 2) Đưa 1 `OutboxPendingMessage` chứa JSON `ContestVoteCastedEvent` từ `contest-service` vào danh sách chờ và chạy `PublishBatchAsync`. 3) Đọc message từ queue và kiểm tra `BasicProperties` cùng khả năng `Deserialize`. |
| 7 | **Dữ liệu để kiểm thử** | Producer=contest-service; RoutingKey=contest.vote.casted; DTO=ContestVoteCastedEvent |
| 8 | **Kết quả mong đợi** | Message định tuyến chính xác tới queue, `MarkPublishedAsync` hoàn tất, và `IntegrationEventSerializer.Deserialize<ContestVoteCastedEvent>` khôi phục nguyên vẹn DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. SH-OUTBOX-0050 — Phát thành công sự kiện `FeedbackSubmittedEvent` với routing key `feedback.submitted` từ `community-service` tới queue đã bind [SH-OUTBOX-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0050 |
| 3 | **Tên kiểm thử** | Phát thành công sự kiện `FeedbackSubmittedEvent` với routing key `feedback.submitted` từ `community-service` tới queue đã bind [SH-OUTBOX-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tích hợp từ `IntegrationEventSerializer.SerializePayload` -> `OutboxPendingMessage` -> `RabbitMqOutboxPublisherBase` trên exchange `jamesthew.events`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Bind một hàng đợi kiểm thử bền vững vào `jamesthew.events` với khóa `feedback.submitted`. 2) Đưa 1 `OutboxPendingMessage` chứa JSON `FeedbackSubmittedEvent` từ `community-service` vào danh sách chờ và chạy `PublishBatchAsync`. 3) Đọc message từ queue và kiểm tra `BasicProperties` cùng khả năng `Deserialize`. |
| 7 | **Dữ liệu để kiểm thử** | Producer=community-service; RoutingKey=feedback.submitted; DTO=FeedbackSubmittedEvent |
| 8 | **Kết quả mong đợi** | Message định tuyến chính xác tới queue, `MarkPublishedAsync` hoàn tất, và `IntegrationEventSerializer.Deserialize<FeedbackSubmittedEvent>` khôi phục nguyên vẹn DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. SH-OUTBOX-0051 — Phát thành công sự kiện `RecipeSharedEvent` với routing key `recipe.shared` từ `community-service` tới queue đã bind [SH-OUTBOX-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0051 |
| 3 | **Tên kiểm thử** | Phát thành công sự kiện `RecipeSharedEvent` với routing key `recipe.shared` từ `community-service` tới queue đã bind [SH-OUTBOX-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tích hợp từ `IntegrationEventSerializer.SerializePayload` -> `OutboxPendingMessage` -> `RabbitMqOutboxPublisherBase` trên exchange `jamesthew.events`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Bind một hàng đợi kiểm thử bền vững vào `jamesthew.events` với khóa `recipe.shared`. 2) Đưa 1 `OutboxPendingMessage` chứa JSON `RecipeSharedEvent` từ `community-service` vào danh sách chờ và chạy `PublishBatchAsync`. 3) Đọc message từ queue và kiểm tra `BasicProperties` cùng khả năng `Deserialize`. |
| 7 | **Dữ liệu để kiểm thử** | Producer=community-service; RoutingKey=recipe.shared; DTO=RecipeSharedEvent |
| 8 | **Kết quả mong đợi** | Message định tuyến chính xác tới queue, `MarkPublishedAsync` hoàn tất, và `IntegrationEventSerializer.Deserialize<RecipeSharedEvent>` khôi phục nguyên vẹn DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. SH-OUTBOX-0052 — Phát thành công sự kiện `MediaUploadedEvent` với routing key `media.uploaded` từ `media-service` tới queue đã bind [SH-OUTBOX-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0052 |
| 3 | **Tên kiểm thử** | Phát thành công sự kiện `MediaUploadedEvent` với routing key `media.uploaded` từ `media-service` tới queue đã bind [SH-OUTBOX-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tích hợp từ `IntegrationEventSerializer.SerializePayload` -> `OutboxPendingMessage` -> `RabbitMqOutboxPublisherBase` trên exchange `jamesthew.events`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Bind một hàng đợi kiểm thử bền vững vào `jamesthew.events` với khóa `media.uploaded`. 2) Đưa 1 `OutboxPendingMessage` chứa JSON `MediaUploadedEvent` từ `media-service` vào danh sách chờ và chạy `PublishBatchAsync`. 3) Đọc message từ queue và kiểm tra `BasicProperties` cùng khả năng `Deserialize`. |
| 7 | **Dữ liệu để kiểm thử** | Producer=media-service; RoutingKey=media.uploaded; DTO=MediaUploadedEvent |
| 8 | **Kết quả mong đợi** | Message định tuyến chính xác tới queue, `MarkPublishedAsync` hoàn tất, và `IntegrationEventSerializer.Deserialize<MediaUploadedEvent>` khôi phục nguyên vẹn DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. SH-OUTBOX-0053 — Broker trả Publisher Confirm NACK: KHÔNG gọi `MarkPublishedAsync`, ghi `MarkFailedAsync` và dừng batch chờ 5s thử lại [SH-OUTBOX-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0053 |
| 3 | **Tên kiểm thử** | Broker trả Publisher Confirm NACK: KHÔNG gọi `MarkPublishedAsync`, ghi `MarkFailedAsync` và dừng batch chờ 5s thử lại [SH-OUTBOX-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `catch` khi `BasicPublishAsync` bị broker từ chối xác nhận (NACK / `PublishException`). |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Inject broker confirm NACK on PersistenceKey=201. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Inject broker confirm NACK on PersistenceKey=201 |
| 8 | **Kết quả mong đợi** | `MarkPublishedAsync` = 0 lần gọi; `MarkFailedAsync(sp, 201, error, ct)` = 1 lần gọi; ngoại lệ được rethrow ra vòng ngoài để nghỉ 5 giây và kết nối lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. SH-OUTBOX-0054 — Kiểm toán Senior QA: Cờ `mandatory: true` gặp routing key không có queue nào bind (`Basic.Return` unroutable) [SH-OUTBOX-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0054 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA: Cờ `mandatory: true` gặp routing key không có queue nào bind (`Basic.Return` unroutable) [SH-OUTBOX-0054] |
| 4 | **Mô tả kiểm thử** | Vì `BasicPublishAsync` đặt `mandatory: true` cùng `publisherConfirmationTrackingEnabled: true`, một sự kiện không có queue nào lắng nghe sẽ bị broker trả lại và ném ngoại lệ thay vì mất âm thầm! |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: RoutingKey = 'unbound.orphan.event' trên exchange `jamesthew.events` không có queue `#`. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey = 'unbound.orphan.event' trên exchange `jamesthew.events` không có queue `#` |
| 8 | **Kết quả mong đợi** | `BasicPublishAsync` ném lỗi unroutable/return, gọi `MarkFailedAsync`, giữ nguyên bản ghi chưa xuất bản trong SQL Outbox (0 silent data loss). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. SH-OUTBOX-0055 — Thông điệp lỗi ngắn `< 1000` ký tự (120 ký tự) được truyền nguyên vẹn vào `MarkFailedAsync` [SH-OUTBOX-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0055 |
| 3 | **Tên kiểm thử** | Thông điệp lỗi ngắn `< 1000` ký tự (120 ký tự) được truyền nguyên vẹn vào `MarkFailedAsync` [SH-OUTBOX-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra biểu thức `ex.Message.Length > 1000 ? ex.Message[..1000] : ex.Message` ở vùng dưới ngưỡng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Simulated publish exception with Message.Length == 120. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Simulated publish exception with Message.Length == 120 |
| 8 | **Kết quả mong đợi** | Chuỗi `error` truyền xuống `MarkFailedAsync` dài đúng 120 ký tự, khớp nguyên văn `ex.Message`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. SH-OUTBOX-0056 — Biên chính xác thông điệp lỗi dài đúng `1000` ký tự không bị cắt thừa [SH-OUTBOX-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0056 |
| 3 | **Tên kiểm thử** | Biên chính xác thông điệp lỗi dài đúng `1000` ký tự không bị cắt thừa [SH-OUTBOX-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra điều kiện biên `1000 > 1000` (`false`) trong logic giới hạn độ dài lỗi Outbox. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Exception Message = repeat('E', 1000). 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Exception Message = repeat('E', 1000) |
| 8 | **Kết quả mong đợi** | `MarkFailedAsync` nhận chuỗi dài đúng `1000` ký tự nguyên vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. SH-OUTBOX-0057 — Biên trên thông điệp lỗi dài `1001` ký tự được cắt gọn chính xác xuống `1000` ký tự (`ex.Message[..1000]`) [SH-OUTBOX-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0057 |
| 3 | **Tên kiểm thử** | Biên trên thông điệp lỗi dài `1001` ký tự được cắt gọn chính xác xuống `1000` ký tự (`ex.Message[..1000]`) [SH-OUTBOX-0057] |
| 4 | **Mô tả kiểm thử** | Ngăn ngừa lỗi `SqlException: String or binary data would be truncated` khi ghi vào cột `LastError NVARCHAR(1000)`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Exception Message = repeat('A', 1000) + 'Z' (1001 chars). 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Exception Message = repeat('A', 1000) + 'Z' (1001 chars) |
| 8 | **Kết quả mong đợi** | `MarkFailedAsync` nhận chuỗi dài đúng `1000` ký tự (ký tự `'Z'` thứ 1001 bị cắt bỏ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. SH-OUTBOX-0058 — Thông điệp lỗi cực dài `8000` ký tự chứa dump chi tiết vẫn bị kẹp an toàn ở `1000` ký tự [SH-OUTBOX-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0058 |
| 3 | **Tên kiểm thử** | Thông điệp lỗi cực dài `8000` ký tự chứa dump chi tiết vẫn bị kẹp an toàn ở `1000` ký tự [SH-OUTBOX-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra độ bền cắt chuỗi với thông báo ngoại lệ lớn bất thường. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Exception Message length = 8000. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Exception Message length = 8000 |
| 8 | **Kết quả mong đợi** | `error.Length == 1000`, bảo vệ tuyệt đối giao dịch cập nhật lỗi SQL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. SH-OUTBOX-0059 — Ngoại lệ có `ex.Message == ""` (chuỗi rỗng) không gây lỗi chỉ số cắt chuỗi [SH-OUTBOX-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0059 |
| 3 | **Tên kiểm thử** | Ngoại lệ có `ex.Message == ""` (chuỗi rỗng) không gây lỗi chỉ số cắt chuỗi [SH-OUTBOX-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra biên độ dài `0` trên biểu thức tam phân cắt chuỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Custom Exception with `Message => string.Empty`. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Custom Exception with `Message => string.Empty` |
| 8 | **Kết quả mong đợi** | `MarkFailedAsync` nhận `""` an toàn không ném `ArgumentOutOfRangeException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. SH-OUTBOX-0060 — Lỗi giữa batch tại phần tử thứ 5/20: 4 phần tử đầu đã `MarkPublished`, phần tử 5 `MarkFailed` và 15 phần tử sau giữ nguyên `Pending` [SH-OUTBOX-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0060 |
| 3 | **Tên kiểm thử** | Lỗi giữa batch tại phần tử thứ 5/20: 4 phần tử đầu đã `MarkPublished`, phần tử 5 `MarkFailed` và 15 phần tử sau giữ nguyên `Pending` [SH-OUTBOX-0060] |
| 4 | **Mô tả kiểm thử** | Xác minh lệnh `throw;` ở dòng 115 `RabbitMqOutboxPublisherBase.cs` ngắt ngay vòng `foreach` khi gặp lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Batch 20 messages [1..20]; fault injected on message #5. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Batch 20 messages [1..20]; fault injected on message #5 |
| 8 | **Kết quả mong đợi** | Messages 1..4 đã publish và `MarkPublishedAsync`; message 5 gọi `MarkFailedAsync` rồi thoát batch; messages 6..20 chưa bị chạm tới và sẽ được phát ở chu kỳ phục hồi sau mà không phát trùng 1..4. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. SH-OUTBOX-0061 — Kiểm toán Senior QA (Cửa sổ At-Least-Once): `BasicPublishAsync` đã ACK nhưng `MarkPublishedAsync` ném lỗi SQL timeout [SH-OUTBOX-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0061 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA (Cửa sổ At-Least-Once): `BasicPublishAsync` đã ACK nhưng `MarkPublishedAsync` ném lỗi SQL timeout [SH-OUTBOX-0061] |
| 4 | **Mô tả kiểm thử** | Mô phỏng sự cố mạng SQL xảy ra đúng giữa thời điểm broker đã nhận message và thời điểm lưu cờ `PublishedAtUtc`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Broker ACK thành công cho Key=301; `MarkPublishedAsync` ném `InvalidOperationException("SQL deadlock")`. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Broker ACK thành công cho Key=301; `MarkPublishedAsync` ném `InvalidOperationException("SQL deadlock")` |
| 8 | **Kết quả mong đợi** | Khối `catch` bắt lỗi SQL, thử gọi `MarkFailedAsync`; bản ghi 301 chưa có `PublishedAtUtc` nên sẽ được phát lại sau 5s — chứng minh yêu cầu bắt buộc consumer phải khử trùng qua `ResolveEventId`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. SH-OUTBOX-0062 — Sự cố kép (Double Fault): `BasicPublishAsync` lỗi VÀ `MarkFailedAsync` cũng ném `SqlException` không làm sập tiến trình Host [SH-OUTBOX-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0062 |
| 3 | **Tên kiểm thử** | Sự cố kép (Double Fault): `BasicPublishAsync` lỗi VÀ `MarkFailedAsync` cũng ném `SqlException` không làm sập tiến trình Host [SH-OUTBOX-0062] |
| 4 | **Mô tả kiểm thử** | Đảm bảo ngoại lệ phát sinh từ `MarkFailedAsync` được vòng `catch (Exception ex)` ngoài cùng của `ExecuteAsync` bắt gọn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Broker mất kết nối đồng thời SQL Server từ chối kết nối trong `MarkFailedAsync`. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Broker mất kết nối đồng thời SQL Server từ chối kết nối trong `MarkFailedAsync` |
| 8 | **Kết quả mong đợi** | Worker ghi log Warning `"RabbitMQ outbox loop failed for {Producer}; retrying in 5s."`, ngủ 5 giây và tiếp tục sống để tự hồi phục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. SH-OUTBOX-0063 — Tự phục hồi khi RabbitMQ chưa sẵn sàng lúc khởi động (`BrokerUnreachableException` -> retry mỗi 5s -> kết nối thành công) [SH-OUTBOX-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0063 |
| 3 | **Tên kiểm thử** | Tự phục hồi khi RabbitMQ chưa sẵn sàng lúc khởi động (`BrokerUnreachableException` -> retry mỗi 5s -> kết nối thành công) [SH-OUTBOX-0063] |
| 4 | **Mô tả kiểm thử** | Mô phỏng kịch bản khởi động `docker compose up` khi container microservice chạy trước khi RabbitMQ mở cổng 5672. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: 2 lần đầu `CreateConnectionAsync` ném `BrokerUnreachableException`; lần thứ 3 broker sẵn sàng với 3 message chờ. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | 2 lần đầu `CreateConnectionAsync` ném `BrokerUnreachableException`; lần thứ 3 broker sẵn sàng với 3 message chờ |
| 8 | **Kết quả mong đợi** | Worker log warning ở 2 lần đầu (cách nhau 5s), kết nối thành công ở lần 3 và xả hết 3 message Outbox không mất dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. SH-OUTBOX-0064 — Tự kết nối lại sau khi RabbitMQ container khởi động lại đột ngột giữa phiên chạy [SH-OUTBOX-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0064 |
| 3 | **Tên kiểm thử** | Tự kết nối lại sau khi RabbitMQ container khởi động lại đột ngột giữa phiên chạy [SH-OUTBOX-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng khối `await using var connection` và `await using var channel` giải phóng tài nguyên hỏng và tạo kết nối mới ở vòng lặp ngoài. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Phát thành công batch 1 -> dừng/khởi động lại broker -> thêm batch 2 vào Outbox. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Phát thành công batch 1 -> dừng/khởi động lại broker -> thêm batch 2 vào Outbox |
| 8 | **Kết quả mong đợi** | Lần phát kế tiếp phát hiện kênh đóng, log warning, nghỉ 5s, mở connection/channel mới, khai báo lại exchange và phát hoàn tất batch 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. SH-OUTBOX-0065 — Xử lý lỗi xung đột cấu hình exchange `406 PRECONDITION_FAILED` không làm chết `BackgroundService` [SH-OUTBOX-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0065 |
| 3 | **Tên kiểm thử** | Xử lý lỗi xung đột cấu hình exchange `406 PRECONDITION_FAILED` không làm chết `BackgroundService` [SH-OUTBOX-0065] |
| 4 | **Mô tả kiểm thử** | Mô phỏng môi trường bẩn đã tồn tại sẵn exchange `jamesthew.events` kiểu `direct` thay vì `topic`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: `ExchangeDeclareAsync` ném `OperationInterruptedException` (ReplyCode 406). 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | `ExchangeDeclareAsync` ném `OperationInterruptedException` (ReplyCode 406) |
| 8 | **Kết quả mong đợi** | Vòng ngoài bắt lỗi, ghi log Warning kèm tên `ProducerName` và thử lại sau 5s để đội vận hành sửa topology mà không cần restart container ứng dụng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. SH-OUTBOX-0066 — Tự phục hồi khi `FetchPendingAsync` ném lỗi kết nối SQL tạm thời [SH-OUTBOX-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0066 |
| 3 | **Tên kiểm thử** | Tự phục hồi khi `FetchPendingAsync` ném lỗi kết nối SQL tạm thời [SH-OUTBOX-0066] |
| 4 | **Mô tả kiểm thử** | Đảm bảo lỗi truy vấn DB đầu chu kỳ không làm thoát vòng lặp `ExecuteAsync`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: `FetchPendingAsync` ném `TimeoutException` ở chu kỳ 1, hồi phục ở chu kỳ 2. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | `FetchPendingAsync` ném `TimeoutException` ở chu kỳ 1, hồi phục ở chu kỳ 2 |
| 8 | **Kết quả mong đợi** | Worker ghi log warning, chờ 5s rồi quét lại thành công ở chu kỳ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. SH-OUTBOX-0067 — Tắt dịch vụ êm ái (`Graceful Shutdown`) khi `stoppingToken` hủy đúng lúc đang ngủ `IdleDelay` [SH-OUTBOX-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0067 |
| 3 | **Tên kiểm thử** | Tắt dịch vụ êm ái (`Graceful Shutdown`) khi `stoppingToken` hủy đúng lúc đang ngủ `IdleDelay` [SH-OUTBOX-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng nhánh `catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Gọi `CancellationTokenSource.Cancel()` khi worker đang ở `Task.Delay(IdleDelay, stoppingToken)`. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Gọi `CancellationTokenSource.Cancel()` khi worker đang ở `Task.Delay(IdleDelay, stoppingToken)` |
| 8 | **Kết quả mong đợi** | `ExecuteAsync` thoát vòng lặp ngay lập tức, giải phóng channel/connection sạch sẽ và KHÔNG ghi log lỗi giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. SH-OUTBOX-0068 — Tắt dịch vụ êm ái ngay trong thời gian chờ backoff 5 giây sau sự cố broker [SH-OUTBOX-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0068 |
| 3 | **Tên kiểm thử** | Tắt dịch vụ êm ái ngay trong thời gian chờ backoff 5 giây sau sự cố broker [SH-OUTBOX-0068] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `Task.Delay(TimeSpan.FromSeconds(5), stoppingToken)` trong khối `catch` không chặn tiến trình tắt host. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Broker đang lỗi -> worker vừa vào `Task.Delay(5s, stoppingToken)` -> hủy `stoppingToken` sau 50ms. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Broker đang lỗi -> worker vừa vào `Task.Delay(5s, stoppingToken)` -> hủy `stoppingToken` sau 50ms |
| 8 | **Kết quả mong đợi** | Hàm thoát sạch trong < 200ms khi `stoppingToken` hủy, không treo host đủ 5 giây. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. SH-OUTBOX-0069 — Hủy `stoppingToken` ngay giữa lúc `BasicPublishAsync` đang chờ: KHÔNG đánh dấu sai `MarkFailedAsync` [SH-OUTBOX-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0069 |
| 3 | **Tên kiểm thử** | Hủy `stoppingToken` ngay giữa lúc `BasicPublishAsync` đang chờ: KHÔNG đánh dấu sai `MarkFailedAsync` [SH-OUTBOX-0069] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lọc `catch (Exception ex) when (ex is not OperationCanceledException)` bảo vệ bản ghi khi host dừng chủ động. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: `stoppingToken` bị hủy trong lúc `BasicPublishAsync` đang await. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | `stoppingToken` bị hủy trong lúc `BasicPublishAsync` đang await |
| 8 | **Kết quả mong đợi** | Bộ lọc `ex is not OperationCanceledException` bỏ qua `MarkFailedAsync` và `MarkPublishedAsync`; bản ghi giữ nguyên trạng thái `Pending` sạch cho lần bật host tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. SH-OUTBOX-0070 — Kiểm toán Senior QA: `TaskCanceledException` nội bộ khi `stoppingToken` CHƯA hủy (timeout confirm kênh) [SH-OUTBOX-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0070 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA: `TaskCanceledException` nội bộ khi `stoppingToken` CHƯA hủy (timeout confirm kênh) [SH-OUTBOX-0070] |
| 4 | **Mô tả kiểm thử** | Phân tích tương tác giữa `when (ex is not OperationCanceledException)` (bên trong) và `when (stoppingToken.IsCancellationRequested)` (bên ngoài): vì `TaskCanceledException` kế thừa `OperationCanceledException`, lỗi timeout nội bộ không thoát worker mà rơi vào `catch (Exception)` ngoài để retry sau 5s! |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: `BasicPublishAsync` ném `TaskCanceledException` trong khi `stoppingToken.IsCancellationRequested == false`. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | `BasicPublishAsync` ném `TaskCanceledException` trong khi `stoppingToken.IsCancellationRequested == false` |
| 8 | **Kết quả mong đợi** | Worker KHÔNG thoát nhầm vòng lặp `while`; ngoại lệ lọt sang `catch (Exception ex)` ngoài cùng, ghi log warning và kết nối lại sau 5 giây. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. SH-OUTBOX-0071 — Không rò rỉ socket/channel qua 50 chu kỳ mất kết nối và kết nối lại liên tiếp [SH-OUTBOX-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0071 |
| 3 | **Tên kiểm thử** | Không rò rỉ socket/channel qua 50 chu kỳ mất kết nối và kết nối lại liên tiếp [SH-OUTBOX-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng `await using` gọi `DisposeAsync` đầy đủ trên cả `IConnection` lẫn `IChannel` sau mỗi lần lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: 50 lần mô phỏng lỗi kết nối liên tiếp với spy `IConnection` / `IChannel`. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | 50 lần mô phỏng lỗi kết nối liên tiếp với spy `IConnection` / `IChannel` |
| 8 | **Kết quả mong đợi** | Đếm `Connection.DisposeAsyncCount == 50` và `Channel.DisposeAsyncCount == 50`; 0 kết nối mồ côi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. SH-OUTBOX-0072 — Kiểm thử hai replica Outbox Publisher chạy song song trên cùng bảng Outbox [SH-OUTBOX-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0072 |
| 3 | **Tên kiểm thử** | Kiểm thử hai replica Outbox Publisher chạy song song trên cùng bảng Outbox [SH-OUTBOX-0072] |
| 4 | **Mô tả kiểm thử** | Xác minh hợp đồng phối hợp khóa hàng SQL (`UPDLOCK, READPAST`) ở lớp triển khai `FetchPendingAsync` hoặc khả năng chịu phát lặp ở consumer. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: 2 thực thể publisher worker cùng đọc nguồn Outbox 40 bản ghi. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | 2 thực thể publisher worker cùng đọc nguồn Outbox 40 bản ghi |
| 8 | **Kết quả mong đợi** | Toàn bộ 40 bản ghi đều được xuất bản (0 bản ghi bị bỏ sót); mọi trường hợp phát trùng do tranh chấp đều giữ cùng `MessageId` để consumer khử trùng an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. SH-OUTBOX-0073 — Kiểm toán hiện tượng chặn đầu hàng (Head-of-Line Blocking) khi bản ghi số 1 lỗi vĩnh viễn và chưa được lọc `AttemptCount` [SH-OUTBOX-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0073 |
| 3 | **Tên kiểm thử** | Kiểm toán hiện tượng chặn đầu hàng (Head-of-Line Blocking) khi bản ghi số 1 lỗi vĩnh viễn và chưa được lọc `AttemptCount` [SH-OUTBOX-0073] |
| 4 | **Mô tả kiểm thử** | Ghi nhận yêu cầu cho các lớp con triển khai `FetchPendingAsync`: nếu không giới hạn số lần thử hoặc sắp xếp backoff, bản ghi hỏng đầu hàng sẽ ném lỗi và ngắt batch. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Row #1 có routingKey dài 300 ký tự vượt giới hạn 255 byte AMQP `shortstr`; Row #2 hợp lệ. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Row #1 có routingKey dài 300 ký tự vượt giới hạn 255 byte AMQP `shortstr`; Row #2 hợp lệ |
| 8 | **Kết quả mong đợi** | Row #1 ném lỗi protocol và được gọi `MarkFailedAsync`; kiểm chứng lớp con cần tăng `RetryCount` trong `MarkFailedAsync` để loại bỏ poison row sau ngưỡng cấu hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. SH-OUTBOX-0074 — Biên độ dài `RoutingKey` đúng 255 ký tự ASCII (giới hạn tối đa AMQP 0-9-1 `shortstr`) [SH-OUTBOX-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0074 |
| 3 | **Tên kiểm thử** | Biên độ dài `RoutingKey` đúng 255 ký tự ASCII (giới hạn tối đa AMQP 0-9-1 `shortstr`) [SH-OUTBOX-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng đóng gói frame AMQP với routing key ở biên trên hợp lệ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: RoutingKey = 'a.' + repeat('r', 253) (tổng 255 ký tự), bound tới queue `#`. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey = 'a.' + repeat('r', 253) (tổng 255 ký tự), bound tới queue `#` |
| 8 | **Kết quả mong đợi** | Phát và confirm ACK thành công, `MarkPublishedAsync` được gọi bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. SH-OUTBOX-0075 — Xử lý `OutboxPendingMessage.MessageId` rỗng `""` kết hợp khôi phục SHA-256 phía consumer [SH-OUTBOX-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0075 |
| 3 | **Tên kiểm thử** | Xử lý `OutboxPendingMessage.MessageId` rỗng `""` kết hợp khôi phục SHA-256 phía consumer [SH-OUTBOX-0075] |
| 4 | **Mô tả kiểm thử** | Đảm bảo đường truyền không sập nếu bản ghi legacy Outbox có `MessageId` rỗng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: OutboxPendingMessage(401, '', 'tip.published', '{"TipId":801}'). 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | OutboxPendingMessage(401, '', 'tip.published', '{"TipId":801}') |
| 8 | **Kết quả mong đợi** | Publisher gửi thành công; consumer gọi `ResolveEventId` tự động sinh mã băm SHA-256 ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. SH-OUTBOX-0076 — Phát payload Outbox dung lượng lớn 256 KB có xác nhận Publisher Confirm [SH-OUTBOX-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0076 |
| 3 | **Tên kiểm thử** | Phát payload Outbox dung lượng lớn 256 KB có xác nhận Publisher Confirm [SH-OUTBOX-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra phân mảnh frame body AMQP (frame_max mặc định 128 KB) với sự kiện lớn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: OutboxPendingMessage với JSON Payload 262.144 bytes. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | OutboxPendingMessage với JSON Payload 262.144 bytes |
| 8 | **Kết quả mong đợi** | RabbitMQ ghép đủ các body frame, trả confirm ACK và consumer nhận đủ 262.144 bytes không hỏng byte nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. SH-OUTBOX-0077 — Tính độc lập múi giờ máy chủ (`Asia/Ho_Chi_Minh` UTC+7) khi ghi `MarkPublishedAsync` [SH-OUTBOX-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0077 |
| 3 | **Tên kiểm thử** | Tính độc lập múi giờ máy chủ (`Asia/Ho_Chi_Minh` UTC+7) khi ghi `MarkPublishedAsync` [SH-OUTBOX-0077] |
| 4 | **Mô tả kiểm thử** | Đảm bảo không có phép cộng/trừ nhầm +7 giờ trên mốc thời gian đánh dấu xuất bản. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Host TZ = UTC+7; so sánh `publishedAtUtc` với `DateTimeOffset.UtcNow`. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Host TZ = UTC+7; so sánh `publishedAtUtc` với `DateTimeOffset.UtcNow` |
| 8 | **Kết quả mong đợi** | Độ lệch tuyệt đối `< 2 giây` so với chuẩn UTC quốc tế. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. SH-OUTBOX-0078 — Tái sử dụng duy nhất 1 `IConnection` và 1 `IChannel` xuyên suốt 60 chu kỳ quét rỗng liên tiếp [SH-OUTBOX-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0078 |
| 3 | **Tên kiểm thử** | Tái sử dụng duy nhất 1 `IConnection` và 1 `IChannel` xuyên suốt 60 chu kỳ quét rỗng liên tiếp [SH-OUTBOX-0078] |
| 4 | **Mô tả kiểm thử** | Đảm bảo worker KHÔNG mở lại TCP connection hay channel mới ở mỗi lần `PublishBatchAsync` khi kênh đang khỏe mạnh. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: 60 idle cycles in `ExecuteAsync` with connection factory spy. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | 60 idle cycles in `ExecuteAsync` with connection factory spy |
| 8 | **Kết quả mong đợi** | `CreateConnectionAsync` = 1 lần duy nhất; `CreateChannelAsync` = 1 lần duy nhất; `ExchangeDeclareAsync` = 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. SH-OUTBOX-0079 — Tái sử dụng cùng 1 `IChannel` xuyên suốt 10 batch có dữ liệu liên tiếp (200 messages) [SH-OUTBOX-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0079 |
| 3 | **Tên kiểm thử** | Tái sử dụng cùng 1 `IChannel` xuyên suốt 10 batch có dữ liệu liên tiếp (200 messages) [SH-OUTBOX-0079] |
| 4 | **Mô tả kiểm thử** | Chứng minh thiết kế hiệu năng cao mở channel ngoài vòng lặp `while (!stoppingToken.IsCancellationRequested)`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: 200 pending messages processed across 10 batches of 20. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | 200 pending messages processed across 10 batches of 20 |
| 8 | **Kết quả mong đợi** | Toàn bộ 200 lệnh `BasicPublishAsync` đi qua cùng 1 channel có tracking confirm, chỉ mở 1 kết nối TCP. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. SH-OUTBOX-0080 — Chờ đầy đủ xác nhận broker khi RabbitMQ bị trễ phản hồi confirm ACK 800ms (mô phỏng áp lực đĩa/memory alarm nhẹ) [SH-OUTBOX-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0080 |
| 3 | **Tên kiểm thử** | Chờ đầy đủ xác nhận broker khi RabbitMQ bị trễ phản hồi confirm ACK 800ms (mô phỏng áp lực đĩa/memory alarm nhẹ) [SH-OUTBOX-0080] |
| 4 | **Mô tả kiểm thử** | Đảm bảo `await channel.BasicPublishAsync` thực sự đợi frame `Basic.Ack` từ broker trước khi sang bước `MarkPublishedAsync`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Dựng kịch bản kiểm thử chịu lỗi trên `RabbitMqOutboxPublisherBase`: Delay broker confirm ACK by 800ms. 2) Chạy vòng lặp `ExecuteAsync` / `PublishBatchAsync` và ghi vết toàn bộ tương tác broker + SQL repository. 3) Đối chiếu trạng thái bản ghi Outbox, log cảnh báo và hành vi tự hồi phục. |
| 7 | **Dữ liệu để kiểm thử** | Delay broker confirm ACK by 800ms |
| 8 | **Kết quả mong đợi** | `MarkPublishedAsync` chỉ được gọi SAU mốc 800ms khi confirm đã về tới client. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. SH-OUTBOX-0081 — Phục hồi sau sự cố sập broker cho `BillingOutboxPublisher` (`billing-service`) với sự kiện `subscription.activated` [SH-OUTBOX-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0081 |
| 3 | **Tên kiểm thử** | Phục hồi sau sự cố sập broker cho `BillingOutboxPublisher` (`billing-service`) với sự kiện `subscription.activated` [SH-OUTBOX-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tính bền bỉ end-to-end khi `BillingOutboxPublisher` đang có bản ghi `subscription.activated` chờ phát thì RabbitMQ mất kết nối rồi sống lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Đưa bản ghi `subscription.activated` vào Outbox của `BillingOutboxPublisher` trong lúc broker đóng cổng. 2) Chờ worker ghi log retry 5s, sau đó mở lại broker và theo dõi queue đích. |
| 7 | **Dữ liệu để kiểm thử** | Producer=billing-service; Class=BillingOutboxPublisher; RoutingKey=subscription.activated; Broker down -> up |
| 8 | **Kết quả mong đợi** | Sau khi broker mở lại, `BillingOutboxPublisher` tự khai báo lại `jamesthew.events`, phát `subscription.activated` với `AppId=billing-service` và đánh dấu `Published`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. SH-OUTBOX-0082 — Khử trùng an toàn khi `BillingOutboxPublisher` phát lặp `subscription.activated` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0082 |
| 3 | **Tên kiểm thử** | Khử trùng an toàn khi `BillingOutboxPublisher` phát lặp `subscription.activated` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0082] |
| 4 | **Mô tả kiểm thử** | Xác minh cặp `BillingOutboxPublisher` + consumer xử lý sự kiện `subscription.activated` đạt ngữ nghĩa Exactly-Once ở tầng hiệu ứng nghiệp vụ nhờ giữ nguyên `MessageId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Giả lập lỗi SQL ở lần gọi `MarkPublishedAsync` đầu tiên của `BillingOutboxPublisher` cho `subscription.activated` (message 1 đã lên broker). 2) Để chu kỳ sau phát lại lần 2 thành công và cho consumer xử lý cả 2 bản tin đến queue. |
| 7 | **Dữ liệu để kiểm thử** | Producer=billing-service; RoutingKey=subscription.activated; Fixed MessageId across retry |
| 8 | **Kết quả mong đợi** | Hai bản tin trên queue mang cùng `MessageId`; `ResolveEventId` phía consumer trả về cùng một khóa giúp bỏ qua bản tin lặp thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. SH-OUTBOX-0083 — Phục hồi sau sự cố sập broker cho `CatalogOutboxPublisher` (`catalog-service`) với sự kiện `recipe.published` [SH-OUTBOX-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0083 |
| 3 | **Tên kiểm thử** | Phục hồi sau sự cố sập broker cho `CatalogOutboxPublisher` (`catalog-service`) với sự kiện `recipe.published` [SH-OUTBOX-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tính bền bỉ end-to-end khi `CatalogOutboxPublisher` đang có bản ghi `recipe.published` chờ phát thì RabbitMQ mất kết nối rồi sống lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Đưa bản ghi `recipe.published` vào Outbox của `CatalogOutboxPublisher` trong lúc broker đóng cổng. 2) Chờ worker ghi log retry 5s, sau đó mở lại broker và theo dõi queue đích. |
| 7 | **Dữ liệu để kiểm thử** | Producer=catalog-service; Class=CatalogOutboxPublisher; RoutingKey=recipe.published; Broker down -> up |
| 8 | **Kết quả mong đợi** | Sau khi broker mở lại, `CatalogOutboxPublisher` tự khai báo lại `jamesthew.events`, phát `recipe.published` với `AppId=catalog-service` và đánh dấu `Published`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. SH-OUTBOX-0084 — Khử trùng an toàn khi `CatalogOutboxPublisher` phát lặp `recipe.published` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0084 |
| 3 | **Tên kiểm thử** | Khử trùng an toàn khi `CatalogOutboxPublisher` phát lặp `recipe.published` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0084] |
| 4 | **Mô tả kiểm thử** | Xác minh cặp `CatalogOutboxPublisher` + consumer xử lý sự kiện `recipe.published` đạt ngữ nghĩa Exactly-Once ở tầng hiệu ứng nghiệp vụ nhờ giữ nguyên `MessageId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Giả lập lỗi SQL ở lần gọi `MarkPublishedAsync` đầu tiên của `CatalogOutboxPublisher` cho `recipe.published` (message 1 đã lên broker). 2) Để chu kỳ sau phát lại lần 2 thành công và cho consumer xử lý cả 2 bản tin đến queue. |
| 7 | **Dữ liệu để kiểm thử** | Producer=catalog-service; RoutingKey=recipe.published; Fixed MessageId across retry |
| 8 | **Kết quả mong đợi** | Hai bản tin trên queue mang cùng `MessageId`; `ResolveEventId` phía consumer trả về cùng một khóa giúp bỏ qua bản tin lặp thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. SH-OUTBOX-0085 — Phục hồi sau sự cố sập broker cho `ContestOutboxPublisher` (`contest-service`) với sự kiện `contest.announced` [SH-OUTBOX-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0085 |
| 3 | **Tên kiểm thử** | Phục hồi sau sự cố sập broker cho `ContestOutboxPublisher` (`contest-service`) với sự kiện `contest.announced` [SH-OUTBOX-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tính bền bỉ end-to-end khi `ContestOutboxPublisher` đang có bản ghi `contest.announced` chờ phát thì RabbitMQ mất kết nối rồi sống lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Đưa bản ghi `contest.announced` vào Outbox của `ContestOutboxPublisher` trong lúc broker đóng cổng. 2) Chờ worker ghi log retry 5s, sau đó mở lại broker và theo dõi queue đích. |
| 7 | **Dữ liệu để kiểm thử** | Producer=contest-service; Class=ContestOutboxPublisher; RoutingKey=contest.announced; Broker down -> up |
| 8 | **Kết quả mong đợi** | Sau khi broker mở lại, `ContestOutboxPublisher` tự khai báo lại `jamesthew.events`, phát `contest.announced` với `AppId=contest-service` và đánh dấu `Published`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. SH-OUTBOX-0086 — Khử trùng an toàn khi `ContestOutboxPublisher` phát lặp `contest.announced` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0086 |
| 3 | **Tên kiểm thử** | Khử trùng an toàn khi `ContestOutboxPublisher` phát lặp `contest.announced` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0086] |
| 4 | **Mô tả kiểm thử** | Xác minh cặp `ContestOutboxPublisher` + consumer xử lý sự kiện `contest.announced` đạt ngữ nghĩa Exactly-Once ở tầng hiệu ứng nghiệp vụ nhờ giữ nguyên `MessageId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Giả lập lỗi SQL ở lần gọi `MarkPublishedAsync` đầu tiên của `ContestOutboxPublisher` cho `contest.announced` (message 1 đã lên broker). 2) Để chu kỳ sau phát lại lần 2 thành công và cho consumer xử lý cả 2 bản tin đến queue. |
| 7 | **Dữ liệu để kiểm thử** | Producer=contest-service; RoutingKey=contest.announced; Fixed MessageId across retry |
| 8 | **Kết quả mong đợi** | Hai bản tin trên queue mang cùng `MessageId`; `ResolveEventId` phía consumer trả về cùng một khóa giúp bỏ qua bản tin lặp thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. SH-OUTBOX-0087 — Phục hồi sau sự cố sập broker cho `CommunityOutboxPublisher` (`community-service`) với sự kiện `feedback.submitted` [SH-OUTBOX-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0087 |
| 3 | **Tên kiểm thử** | Phục hồi sau sự cố sập broker cho `CommunityOutboxPublisher` (`community-service`) với sự kiện `feedback.submitted` [SH-OUTBOX-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tính bền bỉ end-to-end khi `CommunityOutboxPublisher` đang có bản ghi `feedback.submitted` chờ phát thì RabbitMQ mất kết nối rồi sống lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Đưa bản ghi `feedback.submitted` vào Outbox của `CommunityOutboxPublisher` trong lúc broker đóng cổng. 2) Chờ worker ghi log retry 5s, sau đó mở lại broker và theo dõi queue đích. |
| 7 | **Dữ liệu để kiểm thử** | Producer=community-service; Class=CommunityOutboxPublisher; RoutingKey=feedback.submitted; Broker down -> up |
| 8 | **Kết quả mong đợi** | Sau khi broker mở lại, `CommunityOutboxPublisher` tự khai báo lại `jamesthew.events`, phát `feedback.submitted` với `AppId=community-service` và đánh dấu `Published`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. SH-OUTBOX-0088 — Khử trùng an toàn khi `CommunityOutboxPublisher` phát lặp `feedback.submitted` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0088 |
| 3 | **Tên kiểm thử** | Khử trùng an toàn khi `CommunityOutboxPublisher` phát lặp `feedback.submitted` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0088] |
| 4 | **Mô tả kiểm thử** | Xác minh cặp `CommunityOutboxPublisher` + consumer xử lý sự kiện `feedback.submitted` đạt ngữ nghĩa Exactly-Once ở tầng hiệu ứng nghiệp vụ nhờ giữ nguyên `MessageId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Giả lập lỗi SQL ở lần gọi `MarkPublishedAsync` đầu tiên của `CommunityOutboxPublisher` cho `feedback.submitted` (message 1 đã lên broker). 2) Để chu kỳ sau phát lại lần 2 thành công và cho consumer xử lý cả 2 bản tin đến queue. |
| 7 | **Dữ liệu để kiểm thử** | Producer=community-service; RoutingKey=feedback.submitted; Fixed MessageId across retry |
| 8 | **Kết quả mong đợi** | Hai bản tin trên queue mang cùng `MessageId`; `ResolveEventId` phía consumer trả về cùng một khóa giúp bỏ qua bản tin lặp thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. SH-OUTBOX-0089 — Phục hồi sau sự cố sập broker cho `MediaOutboxPublisher` (`media-service`) với sự kiện `media.uploaded` [SH-OUTBOX-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0089 |
| 3 | **Tên kiểm thử** | Phục hồi sau sự cố sập broker cho `MediaOutboxPublisher` (`media-service`) với sự kiện `media.uploaded` [SH-OUTBOX-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng tính bền bỉ end-to-end khi `MediaOutboxPublisher` đang có bản ghi `media.uploaded` chờ phát thì RabbitMQ mất kết nối rồi sống lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Đưa bản ghi `media.uploaded` vào Outbox của `MediaOutboxPublisher` trong lúc broker đóng cổng. 2) Chờ worker ghi log retry 5s, sau đó mở lại broker và theo dõi queue đích. |
| 7 | **Dữ liệu để kiểm thử** | Producer=media-service; Class=MediaOutboxPublisher; RoutingKey=media.uploaded; Broker down -> up |
| 8 | **Kết quả mong đợi** | Sau khi broker mở lại, `MediaOutboxPublisher` tự khai báo lại `jamesthew.events`, phát `media.uploaded` với `AppId=media-service` và đánh dấu `Published`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. SH-OUTBOX-0090 — Khử trùng an toàn khi `MediaOutboxPublisher` phát lặp `media.uploaded` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | SH-OUTBOX-0090 |
| 3 | **Tên kiểm thử** | Khử trùng an toàn khi `MediaOutboxPublisher` phát lặp `media.uploaded` do lỗi SQL sau bước broker ACK [SH-OUTBOX-0090] |
| 4 | **Mô tả kiểm thử** | Xác minh cặp `MediaOutboxPublisher` + consumer xử lý sự kiện `media.uploaded` đạt ngữ nghĩa Exactly-Once ở tầng hiệu ứng nghiệp vụ nhờ giữ nguyên `MessageId`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Giả lập lỗi SQL ở lần gọi `MarkPublishedAsync` đầu tiên của `MediaOutboxPublisher` cho `media.uploaded` (message 1 đã lên broker). 2) Để chu kỳ sau phát lại lần 2 thành công và cho consumer xử lý cả 2 bản tin đến queue. |
| 7 | **Dữ liệu để kiểm thử** | Producer=media-service; RoutingKey=media.uploaded; Fixed MessageId across retry |
| 8 | **Kết quả mong đợi** | Hai bản tin trên queue mang cùng `MessageId`; `ResolveEventId` phía consumer trả về cùng một khóa giúp bỏ qua bản tin lặp thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |
