# SH-CONSUMER — Chính sách Retry, Hằng số Định tuyến & RabbitMqTopicConsumerBase (DLX/DLQ, 406 Fallback & Queue-Local Retry)

- **Service / Thư viện:** `10-shared` — `JamesThew.Shared.Contracts` & `JamesThew.Shared.Messaging` (.NET 10)
- **Phạm vi lớp & thành phần:** `DeliveryRetryPolicy` (`ReadRetryCount`, `CanRetry`), `MessagingConstants` (`Headers`, `RoutingKeys`, `Queues`), `RabbitMqTopicConsumerBase` (`PrefetchCount = 1`, `OnReadyStateChanged`, `DeclareMainQueueWithFallbackAsync`, `ProcessDeliveryAsync`)
- **Mã nguồn đối chiếu:** `shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs`, `shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs`, `shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs`
- **Fixture chuẩn:** 4 bộ Queue + `.dlx` + `.dlq` thực tế (`notification.events`, `backend.subscription-sync`, `backend.contest-sync`, `catalog.engagement-sync`), nâng cấp hai tầng khi gặp lỗi `406 PRECONDITION_FAILED` trên legacy queue, backoff `250ms/500ms/750ms` republish về default exchange `""` cô lập sibling, kiểm toán biến đổi `delivery.RoutingKey` khi retry, và đẩy thẳng poison `JsonException` sang DLQ.
- **Tổng số test case:** **100** (`Critical`: 36 · `Major`: 54 · `Minor`: 10)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `SH-CONSUMER-0001` | `DeliveryRetryPolicy.ReadRetryCount(null)` trả về `0` khi message không có bảng `Headers` [SH-CONSUMER-0001] | Critical | Untested |
| 2 | `SH-CONSUMER-0002` | `ReadRetryCount` trả về `0` khi bảng `Headers` rỗng không chứa khóa `x-retry-count` [SH-CONSUMER-0002] | Major | Untested |
| 3 | `SH-CONSUMER-0003` | `ReadRetryCount` trả về `0` khi khóa `x-retry-count` tồn tại nhưng giá trị là `null` [SH-CONSUMER-0003] | Major | Untested |
| 4 | `SH-CONSUMER-0004` | `ReadRetryCount` đọc chính xác kiểu `int` (`Int32`) ở các mức `0`, `1`, `2`, `3` [SH-CONSUMER-0004] | Critical | Untested |
| 5 | `SH-CONSUMER-0005` | `ReadRetryCount` đọc và ép kiểu chính xác giá trị `long` (`Int64`, kiểu số mặc định AMQP table) sang `int` [SH-CONSUMER-0005] | Critical | Untested |
| 6 | `SH-CONSUMER-0006` | `ReadRetryCount` giải mã chính xác mảng `byte[]` chứa chuỗi số UTF-8 (`"2"`) [SH-CONSUMER-0006] | Major | Untested |
| 7 | `SH-CONSUMER-0007` | `ReadRetryCount` trả về `0` an toàn khi mảng `byte[]` chứa chuỗi không phải số (`"abc"`) [SH-CONSUMER-0007] | Major | Untested |
| 8 | `SH-CONSUMER-0008` | `ReadRetryCount` trả về `0` khi mảng `byte[]` rỗng (`Array.Empty<byte>()`)  [SH-CONSUMER-0008] | Minor | Untested |
| 9 | `SH-CONSUMER-0009` | Kiểm toán `ReadRetryCount` với kiểu lạ (`string "2"`, `double 2.0`, `short (short)2`, `bool true`) rơi vào nhánh `_ => 0` [SH-CONSUMER-0009] | Minor | Untested |
| 10 | `SH-CONSUMER-0010` | Phân biệt chữ hoa/thường trên tên header `X-Retry-Count` so với hằng chuẩn `x-retry-count` [SH-CONSUMER-0010] | Minor | Untested |
| 11 | `SH-CONSUMER-0011` | `CanRetry` trả về `false` ngay lập tức ở lần thử đầu (`currentRetryCount = 0`) khi ngoại lệ là `JsonException` [SH-CONSUMER-0011] | Critical | Untested |
| 12 | `SH-CONSUMER-0012` | `CanRetry` trả về `false` ngay lập tức với lớp con kế thừa `JsonException` (`JsonReaderException`) [SH-CONSUMER-0012] | Critical | Untested |
| 13 | `SH-CONSUMER-0013` | `CanRetry` trả về `true` ở lần lỗi tạm thời thứ 1 (`currentRetryCount = 0 < 3`) [SH-CONSUMER-0013] | Critical | Untested |
| 14 | `SH-CONSUMER-0014` | `CanRetry` trả về `true` ở lần lỗi tạm thời thứ 2 (`currentRetryCount = 1 < 3`) [SH-CONSUMER-0014] | Major | Untested |
| 15 | `SH-CONSUMER-0015` | `CanRetry` trả về `true` ở lần lỗi tạm thời thứ 3 (`currentRetryCount = 2 < 3`) [SH-CONSUMER-0015] | Major | Untested |
| 16 | `SH-CONSUMER-0016` | `CanRetry` trả về `false` ở lần giao thứ 4 khi đã cạn 3 lần retry (`currentRetryCount = 3`, `maxRetries = 3`) [SH-CONSUMER-0016] | Critical | Untested |
| 17 | `SH-CONSUMER-0017` | `CanRetry` trả về `false` khi `currentRetryCount` vượt xa ngưỡng (`99`) [SH-CONSUMER-0017] | Minor | Untested |
| 18 | `SH-CONSUMER-0018` | `CanRetry` hỗ trợ cấu hình `maxRetries = 0` (tắt hoàn toàn retry cho consumer đặc biệt) [SH-CONSUMER-0018] | Minor | Untested |
| 19 | `SH-CONSUMER-0019` | `CanRetry` hỗ trợ ngưỡng tùy chỉnh `maxRetries = 5` (`count=4 -> true`, `count=5 -> false`) [SH-CONSUMER-0019] | Minor | Untested |
| 20 | `SH-CONSUMER-0020` | Tính hữu hạn khi header `x-retry-count` bị âm (`-1`): tăng dần tới `3` và kết thúc không lặp vô tận [SH-CONSUMER-0020] | Minor | Untested |
| 21 | `SH-CONSUMER-0021` | Bất biến hằng số gốc `MessagingConstants`: `ExchangeName = "jamesthew.events"`, `DefaultSchemaVersion = 1`, `MaxRetryAttempts = 3` [SH-CONSUMER-0021] | Critical | Untested |
| 22 | `SH-CONSUMER-0022` | Bất biến bộ 4 tên header chuẩn trong `MessagingConstants.Headers` [SH-CONSUMER-0022] | Major | Untested |
| 23 | `SH-CONSUMER-0023` | Tính đầy đủ và không trùng lặp của toàn bộ 11 `MessagingConstants.RoutingKeys` [SH-CONSUMER-0023] | Critical | Untested |
| 24 | `SH-CONSUMER-0024` | Tính tách biệt không đụng độ của 4 bộ Queue + DLX + DLQ trong `MessagingConstants.Queues` [SH-CONSUMER-0024] | Critical | Untested |
| 25 | `SH-CONSUMER-0025` | Đồng bộ hằng số exchange giữa `MessagingConstants.ExchangeName` và `AppConstants.RabbitMq` [SH-CONSUMER-0025] | Major | Untested |
| 26 | `SH-CONSUMER-0026` | Khi `RabbitMQ:Enabled = false`, consumer gọi `OnReadyStateChanged(false)`, ghi log Information và thoát ngay [SH-CONSUMER-0026] | Critical | Untested |
| 27 | `SH-CONSUMER-0027` | Trình tự khai báo topology chuẩn khi khởi động: Main Exchange -> DLX (`topic`, durable) -> DLQ -> Bind DLQ với `"#"` [SH-CONSUMER-0027] | Critical | Untested |
| 28 | `SH-CONSUMER-0028` | Khai báo hàng đợi chính bền vững kèm tham số `x-dead-letter-exchange = DeadLetterExchange` [SH-CONSUMER-0028] | Critical | Untested |
| 29 | `SH-CONSUMER-0029` | Vòng lặp gắn kết đa mẫu `BindingPatterns` lên exchange `jamesthew.events` [SH-CONSUMER-0029] | Major | Untested |
| 30 | `SH-CONSUMER-0030` | Khai báo lặp lại (Idempotent Re-declare) cùng `BindingPatterns` khi consumer kết nối lại không gây lỗi [SH-CONSUMER-0030] | Major | Untested |
| 31 | `SH-CONSUMER-0031` | Cấu hình QoS công bằng mặc định `BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false)` [SH-CONSUMER-0031] | Major | Untested |
| 32 | `SH-CONSUMER-0032` | Lớp con ghi đè `protected virtual ushort PrefetchCount => 10` được áp dụng vào `BasicQosAsync` [SH-CONSUMER-0032] | Minor | Untested |
| 33 | `SH-CONSUMER-0033` | Bắt đầu tiêu thụ với `autoAck: false` (chỉ xác nhận thủ công sau khi `HandleMessageAsync` thành công) [SH-CONSUMER-0033] | Critical | Untested |
| 34 | `SH-CONSUMER-0034` | Báo trạng thái sẵn sàng `OnReadyStateChanged(true)` CHỈ SAU KHI `BasicConsumeAsync` đã đăng ký thành công [SH-CONSUMER-0034] | Major | Untested |
| 35 | `SH-CONSUMER-0035` | Đảm bảo khối `finally` luôn gọi `OnReadyStateChanged(false)` khi mất kết nối, gặp lỗi hoặc dừng host [SH-CONSUMER-0035] | Critical | Untested |
| 36 | `SH-CONSUMER-0036` | Kiểm toán Senior QA (406 Recovery Tầng 1): Tự xóa và nâng cấp Legacy Queue rỗng/chưa có consumer để gắn DLX [SH-CONSUMER-0036] | Critical | Untested |
| 37 | `SH-CONSUMER-0037` | Kiểm toán Senior QA (406 Recovery Tầng 2): Gắn thụ động (`QueueDeclarePassiveAsync`) khi Legacy Queue đang chứa message tồn đọng [SH-CONSUMER-0037] | Critical | Untested |
| 38 | `SH-CONSUMER-0038` | Kiểm toán Senior QA (Hệ quả Passive Legacy Queue): `BasicNack(requeue: false)` trên queue không có DLX sẽ hủy message thay vì vào DLQ [SH-CONSUMER-0038] | Major | Untested |
| 39 | `SH-CONSUMER-0039` | Ngoại lệ `OperationInterruptedException` khác mã `406` (ví dụ `403 ACCESS_REFUSED`) KHÔNG kích hoạt nhánh xóa queue [SH-CONSUMER-0039] | Critical | Untested |
| 40 | `SH-CONSUMER-0040` | Tự động thử lại mỗi 5 giây khi RabbitMQ chưa mở lúc consumer khởi động và chuyển sang `Ready = true` khi broker sống [SH-CONSUMER-0040] | Critical | Untested |
| 41 | `SH-CONSUMER-0041` | Hủy kết nối chờ `Task.Delay(Timeout.Infinite, stoppingToken)` và đóng sạch channel/connection khi host dừng [SH-CONSUMER-0041] | Critical | Untested |
| 42 | `SH-CONSUMER-0042` | Khôi phục tiêu thụ tự động sau khi kết nối broker bị đóng từ phía server (connection reset) [SH-CONSUMER-0042] | Major | Untested |
| 43 | `SH-CONSUMER-0043` | Xác minh bộ ba topology bền vững `notification.events` + `notification.events.dlx` + `notification.events.dlq` cho `NotificationEventConsumer` [SH-CONSUMER-0043] | Major | Untested |
| 44 | `SH-CONSUMER-0044` | Xác minh bộ ba topology bền vững `backend.subscription-sync` + `backend.subscription-sync.dlx` + `backend.subscription-sync.dlq` cho `SubscriptionSyncConsumer` [SH-CONSUMER-0044] | Major | Untested |
| 45 | `SH-CONSUMER-0045` | Xác minh bộ ba topology bền vững `backend.contest-sync` + `backend.contest-sync.dlx` + `backend.contest-sync.dlq` cho `ContestSyncConsumer` [SH-CONSUMER-0045] | Major | Untested |
| 46 | `SH-CONSUMER-0046` | Xác minh bộ ba topology bền vững `catalog.engagement-sync` + `catalog.engagement-sync.dlx` + `catalog.engagement-sync.dlq` cho `CatalogEngagementConsumer` [SH-CONSUMER-0046] | Major | Untested |
| 47 | `SH-CONSUMER-0047` | Khớp chính xác routing key `subscription.activated` tới `backend.subscription-sync` [SH-CONSUMER-0047] | Major | Untested |
| 48 | `SH-CONSUMER-0048` | Khớp đại diện một từ `subscription.*` nhận cả `subscription.activated` và `subscription.expired` [SH-CONSUMER-0048] | Major | Untested |
| 49 | `SH-CONSUMER-0049` | Mẫu một từ `contest.*` nhận `contest.created`, `contest.announced` nhưng KHÔNG nhận `contest.vote.casted` (3 từ) [SH-CONSUMER-0049] | Major | Untested |
| 50 | `SH-CONSUMER-0050` | Mẫu đa từ `contest.#` nhận trọn bộ `contest.created`, `contest.announced` và `contest.vote.casted` [SH-CONSUMER-0050] | Major | Untested |
| 51 | `SH-CONSUMER-0051` | Mẫu `feedback.*` nhận `feedback.submitted` và `feedback.deleted` cho `catalog.engagement-sync` [SH-CONSUMER-0051] | Major | Untested |
| 52 | `SH-CONSUMER-0052` | Cách ly topic: sự kiện `media.uploaded` KHÔNG bị giao nhầm sang `backend.subscription-sync` [SH-CONSUMER-0052] | Major | Untested |
| 53 | `SH-CONSUMER-0053` | Cách ly topic: sự kiện `recipe.published` KHÔNG bị giao nhầm sang `backend.contest-sync` [SH-CONSUMER-0053] | Major | Untested |
| 54 | `SH-CONSUMER-0054` | Fan-out đồng thời sự kiện `contest.announced` tới CẢ `notification.events` VÀ `backend.contest-sync` [SH-CONSUMER-0054] | Major | Untested |
| 55 | `SH-CONSUMER-0055` | Fan-out đồng thời sự kiện `subscription.activated` tới CẢ `notification.events` VÀ `backend.subscription-sync` [SH-CONSUMER-0055] | Major | Untested |
| 56 | `SH-CONSUMER-0056` | Mẫu đại diện toàn phần `#` trên `DeadLetterQueue` bắt mọi routing key bị `BasicNack(requeue: false)` [SH-CONSUMER-0056] | Major | Untested |
| 57 | `SH-CONSUMER-0057` | Gắn nhiều pattern trùng phủ (`contest.*` và `contest.created`) trên cùng 1 queue chỉ giao 1 bản sao duy nhất [SH-CONSUMER-0057] | Major | Untested |
| 58 | `SH-CONSUMER-0058` | Phân biệt hoa-thường trên AMQP topic:發 `SUBSCRIPTION.ACTIVATED` viết hoa không khớp pattern `subscription.*` [SH-CONSUMER-0058] | Major | Untested |
| 59 | `SH-CONSUMER-0059` | Sự kiện `tip.published` định tuyến chính xác tới `notification.events` mà không chạm `catalog.engagement-sync` [SH-CONSUMER-0059] | Major | Untested |
| 60 | `SH-CONSUMER-0060` | Sự kiện `recipe.shared` định tuyến tới `catalog.engagement-sync` để cộng dồn lượt chia sẻ [SH-CONSUMER-0060] | Major | Untested |
| 61 | `SH-CONSUMER-0061` | Xử lý thành công ngay lần giao đầu tiên: gọi `BasicAckAsync(deliveryTag, multiple: false)` đúng 1 lần [SH-CONSUMER-0061] | Critical | Untested |
| 62 | `SH-CONSUMER-0062` | Truyền an toàn `MessageId = null` xuống `HandleMessageAsync` khi producer ngoài không gắn `BasicProperties.MessageId` [SH-CONSUMER-0062] | Major | Untested |
| 63 | `SH-CONSUMER-0063` | Bảo toàn `delivery.RoutingKey` gốc (`"recipe.published"`) ở lần giao đầu tiên từ exchange `jamesthew.events` [SH-CONSUMER-0063] | Major | Untested |
| 64 | `SH-CONSUMER-0064` | Kiểm toán Senior QA (Phát hiện Nghiêm trọng dòng 129 & 172-175): Đổi `delivery.RoutingKey` thành `QueueName` khi Republish Retry qua Default Exchange! [SH-CONSUMER-0064] | Critical | Untested |
| 65 | `SH-CONSUMER-0065` | Kiểm chứng bảo toàn `BasicProperties.Type` giữ nguyên routing key gốc xuyên suốt cả 3 lần retry republish [SH-CONSUMER-0065] | Critical | Untested |
| 66 | `SH-CONSUMER-0066` | Cô lập retry nội bộ hàng đợi (Sibling Isolation): Republish vào `exchange: ""` KHÔNG làm consumer anh em nhận lặp sự kiện [SH-CONSUMER-0066] | Critical | Untested |
| 67 | `SH-CONSUMER-0067` | Độ trễ backoff tuyến tính lần retry thứ 1: `250 * (0 + 1) = 250ms` và tăng `x-retry-count` lên `1` [SH-CONSUMER-0067] | Major | Untested |
| 68 | `SH-CONSUMER-0068` | Độ trễ backoff tuyến tính lần retry thứ 2: `250 * (1 + 1) = 500ms` và tăng `x-retry-count` lên `2` [SH-CONSUMER-0068] | Major | Untested |
| 69 | `SH-CONSUMER-0069` | Độ trễ backoff tuyến tính lần retry thứ 3: `250 * (2 + 1) = 750ms` và tăng `x-retry-count` lên `3` [SH-CONSUMER-0069] | Major | Untested |
| 70 | `SH-CONSUMER-0070` | Lần thất bại thứ 4 (`x-retry-count = 3` cạn quota `MaxRetryAttempts = 3`): gọi `BasicNackAsync(requeue: false)` chuyển thẳng sang DLQ [SH-CONSUMER-0070] | Critical | Untested |
| 71 | `SH-CONSUMER-0071` | Hồi phục thành công ở lần thử thứ 3 (`x-retry-count = 2`): `BasicAckAsync` hoàn tất và DLQ hoàn toàn rỗng [SH-CONSUMER-0071] | Critical | Untested |
| 72 | `SH-CONSUMER-0072` | Poison JSON (`JsonException` từ `IntegrationEventSerializer.Deserialize`): chuyển thẳng sang DLQ ngay lần đầu với `0` lần retry [SH-CONSUMER-0072] | Critical | Untested |
| 73 | `SH-CONSUMER-0073` | Worker tiếp tục sống khỏe và xử lý ngay bản tin hợp lệ tiếp theo sau khi vừa đẩy 1 poison message sang DLQ [SH-CONSUMER-0073] | Critical | Untested |
| 74 | `SH-CONSUMER-0074` | Bảo toàn các header tùy chỉnh sẵn có (`x-schema-version`, `x-producer`, `x-correlation-id`) khi sao chép dictionary sang `retryProps` [SH-CONSUMER-0074] | Major | Untested |
| 75 | `SH-CONSUMER-0075` | Khởi tạo mới dictionary `Headers` an toàn khi message gốc có `BasicProperties.Headers == null` [SH-CONSUMER-0075] | Major | Untested |
| 76 | `SH-CONSUMER-0076` | Bảo toàn `BasicProperties.MessageId` qua toàn bộ các bước retry republish và khi rơi vào DLQ [SH-CONSUMER-0076] | Critical | Untested |
| 77 | `SH-CONSUMER-0077` | Gán mặc định `ContentType = "application/json"` trên bản tin retry khi message gốc thiếu `ContentType` [SH-CONSUMER-0077] | Minor | Untested |
| 78 | `SH-CONSUMER-0078` | Bản tin retry luôn đặt `DeliveryModes.Persistent` và `mandatory: false` trên default exchange [SH-CONSUMER-0078] | Major | Untested |
| 79 | `SH-CONSUMER-0079` | Bảo toàn nguyên vẹn mảng byte `delivery.Body` qua 3 lần republish retry không làm hỏng dữ liệu UTF-8 [SH-CONSUMER-0079] | Major | Untested |
| 80 | `SH-CONSUMER-0080` | Không gọi `BasicAckAsync` khi `channel.IsOpen == false` sau khi `HandleMessageAsync` hoàn tất [SH-CONSUMER-0080] | Major | Untested |
| 81 | `SH-CONSUMER-0081` | Thoát sớm không gọi `BasicPublishAsync` hay `BasicNackAsync` trong khối `catch` nếu `channel.IsOpen == false` [SH-CONSUMER-0081] | Critical | Untested |
| 82 | `SH-CONSUMER-0082` | Thứ tự an toàn trong nhánh retry: `BasicPublishAsync` bản tin mới hoàn tất TRƯỚC KHI `BasicAckAsync` bản tin cũ [SH-CONSUMER-0082] | Critical | Untested |
| 83 | `SH-CONSUMER-0083` | Ghi log Error đầy đủ `ConsumerName`, `RoutingKey` và số thứ tự `Attempt` (`retryCount + 1`: `1, 2, 3, 4`) mỗi khi lỗi [SH-CONSUMER-0083] | Major | Untested |
| 84 | `SH-CONSUMER-0084` | Xử lý bản tin trùng lặp (Duplicate Delivery cùng `MessageId`): handler idempotent bỏ qua hiệu ứng phụ và vẫn `BasicAckAsync` [SH-CONSUMER-0084] | Critical | Untested |
| 85 | `SH-CONSUMER-0085` | Xử lý an toàn routing key lạ chưa hỗ trợ trong `HandleMessageAsync` (bỏ qua có ghi log và ACK thay vì lặp retry vô ích) [SH-CONSUMER-0085] | Major | Untested |
| 86 | `SH-CONSUMER-0086` | Hủy `stoppingToken` đúng lúc đang chờ backoff retry `Task.Delay(500ms, cancellationToken)` [SH-CONSUMER-0086] | Critical | Untested |
| 87 | `SH-CONSUMER-0087` | Truyền đúng `stoppingToken` vào `HandleMessageAsync(..., cancellationToken)` để hủy sớm truy vấn EF Core / HTTP [SH-CONSUMER-0087] | Major | Untested |
| 88 | `SH-CONSUMER-0088` | Metadata `x-death` do RabbitMQ tự động gắn khi message bị `BasicNack(requeue: false)` sang `DeadLetterQueue` [SH-CONSUMER-0088] | Major | Untested |
| 89 | `SH-CONSUMER-0089` | Quy trình Replay vận hành từ DLQ về Queue chính sau khi khắc phục lỗi hạ tầng [SH-CONSUMER-0089] | Major | Untested |
| 90 | `SH-CONSUMER-0090` | Tuần tự hóa xử lý khi `PrefetchCount = 1`: message thứ 2 chỉ vào `HandleMessageAsync` SAU KHI message thứ 1 đã ACK [SH-CONSUMER-0090] | Major | Untested |
| 91 | `SH-CONSUMER-0091` | Chia tải song song (Competing Consumers) khi chạy 2 instance của cùng `ConsumerName` trên cùng `QueueName` [SH-CONSUMER-0091] | Critical | Untested |
| 92 | `SH-CONSUMER-0092` | Chống nghẽn hàng đợi (Anti-Starvation) khi Message #1 gặp lỗi retry: republish về cuối hàng đợi cho phép Message #2 chạy trước [SH-CONSUMER-0092] | Major | Untested |
| 93 | `SH-CONSUMER-0093` | Kiểm thử ngoại lệ `OutOfMemoryException` / `InvalidOperationException` từ DI scope bên trong `HandleMessageAsync` [SH-CONSUMER-0093] | Major | Untested |
| 94 | `SH-CONSUMER-0094` | Tương thích header `x-retry-count` dạng `long` (`2L`) do công cụ RabbitMQ Management UI / Shovel phát vào [SH-CONSUMER-0094] | Major | Untested |
| 95 | `SH-CONSUMER-0095` | Tương thích header `x-retry-count` dạng `byte[]` UTF-8 `"3"` từ script vận hành ngoài: từ chối retry ngay và đẩy DLQ [SH-CONSUMER-0095] | Major | Untested |
| 96 | `SH-CONSUMER-0096` | Xử lý payload rỗng `0 byte` gửi tới consumer sử dụng `IntegrationEventSerializer.Deserialize`: vào thẳng DLQ không retry [SH-CONSUMER-0096] | Major | Untested |
| 97 | `SH-CONSUMER-0097` | Kiểm thử chịu tải 500 sự kiện liên tiếp qua `RabbitMqTopicConsumerBase` không rò rỉ vùng nhớ `ReadOnlyMemory<byte>` [SH-CONSUMER-0097] | Minor | Untested |
| 98 | `SH-CONSUMER-0098` | Xác minh hành vi khi `BasicProperties` hoàn toàn `null` (giao thức thô tối giản): không ném `NullReferenceException` [SH-CONSUMER-0098] | Major | Untested |
| 99 | `SH-CONSUMER-0099` | Đảm bảo `multiple: false` trên cả `BasicAckAsync` và `BasicNackAsync` để không vô tình xác nhận/hủy lây sang deliveryTag trước đó [SH-CONSUMER-0099] | Critical | Untested |
| 100 | `SH-CONSUMER-0100` | Tích hợp khép kín Publisher -> Topic Exchange -> Consumer -> Retry -> DLQ cho luồng lỗi và luồng thành công [SH-CONSUMER-0100] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. SH-CONSUMER-0001 — `DeliveryRetryPolicy.ReadRetryCount(null)` trả về `0` khi message không có bảng `Headers` [SH-CONSUMER-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0001 |
| 3 | **Tên kiểm thử** | `DeliveryRetryPolicy.ReadRetryCount(null)` trả về `0` khi message không có bảng `Headers` [SH-CONSUMER-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: headers = null. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | headers = null |
| 8 | **Kết quả mong đợi** | Trả về `0` an toàn không ném `NullReferenceException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. SH-CONSUMER-0002 — `ReadRetryCount` trả về `0` khi bảng `Headers` rỗng không chứa khóa `x-retry-count` [SH-CONSUMER-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0002 |
| 3 | **Tên kiểm thử** | `ReadRetryCount` trả về `0` khi bảng `Headers` rỗng không chứa khóa `x-retry-count` [SH-CONSUMER-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: headers = new Dictionary<string, object?>(). 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | headers = new Dictionary<string, object?>() |
| 8 | **Kết quả mong đợi** | Trả về `0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. SH-CONSUMER-0003 — `ReadRetryCount` trả về `0` khi khóa `x-retry-count` tồn tại nhưng giá trị là `null` [SH-CONSUMER-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0003 |
| 3 | **Tên kiểm thử** | `ReadRetryCount` trả về `0` khi khóa `x-retry-count` tồn tại nhưng giá trị là `null` [SH-CONSUMER-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: headers = {"x-retry-count": null}. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | headers = {"x-retry-count": null} |
| 8 | **Kết quả mong đợi** | Trả về `0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. SH-CONSUMER-0004 — `ReadRetryCount` đọc chính xác kiểu `int` (`Int32`) ở các mức `0`, `1`, `2`, `3` [SH-CONSUMER-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0004 |
| 3 | **Tên kiểm thử** | `ReadRetryCount` đọc chính xác kiểu `int` (`Int32`) ở các mức `0`, `1`, `2`, `3` [SH-CONSUMER-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: headers["x-retry-count"] = (int)2. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | headers["x-retry-count"] = (int)2 |
| 8 | **Kết quả mong đợi** | Trả về `2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. SH-CONSUMER-0005 — `ReadRetryCount` đọc và ép kiểu chính xác giá trị `long` (`Int64`, kiểu số mặc định AMQP table) sang `int` [SH-CONSUMER-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0005 |
| 3 | **Tên kiểm thử** | `ReadRetryCount` đọc và ép kiểu chính xác giá trị `long` (`Int64`, kiểu số mặc định AMQP table) sang `int` [SH-CONSUMER-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: headers["x-retry-count"] = 3L. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | headers["x-retry-count"] = 3L |
| 8 | **Kết quả mong đợi** | Nhánh `long longCount => (int)longCount` trả về `3`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. SH-CONSUMER-0006 — `ReadRetryCount` giải mã chính xác mảng `byte[]` chứa chuỗi số UTF-8 (`"2"`) [SH-CONSUMER-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0006 |
| 3 | **Tên kiểm thử** | `ReadRetryCount` giải mã chính xác mảng `byte[]` chứa chuỗi số UTF-8 (`"2"`) [SH-CONSUMER-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: headers["x-retry-count"] = Encoding.UTF8.GetBytes("2"). 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | headers["x-retry-count"] = Encoding.UTF8.GetBytes("2") |
| 8 | **Kết quả mong đợi** | Nhánh `byte[] bytes when int.TryParse(...)` trả về `2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. SH-CONSUMER-0007 — `ReadRetryCount` trả về `0` an toàn khi mảng `byte[]` chứa chuỗi không phải số (`"abc"`) [SH-CONSUMER-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0007 |
| 3 | **Tên kiểm thử** | `ReadRetryCount` trả về `0` an toàn khi mảng `byte[]` chứa chuỗi không phải số (`"abc"`) [SH-CONSUMER-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: headers["x-retry-count"] = Encoding.UTF8.GetBytes("abc"). 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | headers["x-retry-count"] = Encoding.UTF8.GetBytes("abc") |
| 8 | **Kết quả mong đợi** | `int.TryParse` trả `false`, hàm trả về `0` không ném `FormatException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. SH-CONSUMER-0008 — `ReadRetryCount` trả về `0` khi mảng `byte[]` rỗng (`Array.Empty<byte>()`)  [SH-CONSUMER-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0008 |
| 3 | **Tên kiểm thử** | `ReadRetryCount` trả về `0` khi mảng `byte[]` rỗng (`Array.Empty<byte>()`)  [SH-CONSUMER-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: headers["x-retry-count"] = byte[0]. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | headers["x-retry-count"] = byte[0] |
| 8 | **Kết quả mong đợi** | Trả về `0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. SH-CONSUMER-0009 — Kiểm toán `ReadRetryCount` với kiểu lạ (`string "2"`, `double 2.0`, `short (short)2`, `bool true`) rơi vào nhánh `_ => 0` [SH-CONSUMER-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0009 |
| 3 | **Tên kiểm thử** | Kiểm toán `ReadRetryCount` với kiểu lạ (`string "2"`, `double 2.0`, `short (short)2`, `bool true`) rơi vào nhánh `_ => 0` [SH-CONSUMER-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: headers["x-retry-count"] = "2" (string) hoặc (short)2. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | headers["x-retry-count"] = "2" (string) hoặc (short)2 |
| 8 | **Kết quả mong đợi** | Trả về `0`; ghi nhận producer/consumer nội bộ luôn ghi kiểu `int` qua `headers[RetryCount] = retryCount + 1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. SH-CONSUMER-0010 — Phân biệt chữ hoa/thường trên tên header `X-Retry-Count` so với hằng chuẩn `x-retry-count` [SH-CONSUMER-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0010 |
| 3 | **Tên kiểm thử** | Phân biệt chữ hoa/thường trên tên header `X-Retry-Count` so với hằng chuẩn `x-retry-count` [SH-CONSUMER-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: Dictionary Ordinal với khóa `"X-Retry-Count": 2`. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | Dictionary Ordinal với khóa `"X-Retry-Count": 2` |
| 8 | **Kết quả mong đợi** | `TryGetValue("x-retry-count")` trả `false` -> `0`; khẳng định mọi nơi phải dùng `MessagingConstants.Headers.RetryCount`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. SH-CONSUMER-0011 — `CanRetry` trả về `false` ngay lập tức ở lần thử đầu (`currentRetryCount = 0`) khi ngoại lệ là `JsonException` [SH-CONSUMER-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0011 |
| 3 | **Tên kiểm thử** | `CanRetry` trả về `false` ngay lập tức ở lần thử đầu (`currentRetryCount = 0`) khi ngoại lệ là `JsonException` [SH-CONSUMER-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: exception = new JsonException('Malformed'), currentRetryCount = 0. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | exception = new JsonException('Malformed'), currentRetryCount = 0 |
| 8 | **Kết quả mong đợi** | Trả về `false` (không retry poison JSON dù mới lỗi lần đầu). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. SH-CONSUMER-0012 — `CanRetry` trả về `false` ngay lập tức với lớp con kế thừa `JsonException` (`JsonReaderException`) [SH-CONSUMER-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0012 |
| 3 | **Tên kiểm thử** | `CanRetry` trả về `false` ngay lập tức với lớp con kế thừa `JsonException` (`JsonReaderException`) [SH-CONSUMER-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: exception = derived JsonException, currentRetryCount = 0. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | exception = derived JsonException, currentRetryCount = 0 |
| 8 | **Kết quả mong đợi** | `exception is JsonException` khớp cả lớp con -> trả về `false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. SH-CONSUMER-0013 — `CanRetry` trả về `true` ở lần lỗi tạm thời thứ 1 (`currentRetryCount = 0 < 3`) [SH-CONSUMER-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0013 |
| 3 | **Tên kiểm thử** | `CanRetry` trả về `true` ở lần lỗi tạm thời thứ 1 (`currentRetryCount = 0 < 3`) [SH-CONSUMER-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: InvalidOperationException('SQL busy'), currentRetryCount = 0. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | InvalidOperationException('SQL busy'), currentRetryCount = 0 |
| 8 | **Kết quả mong đợi** | Trả về `true` (cho phép retry lần 1). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. SH-CONSUMER-0014 — `CanRetry` trả về `true` ở lần lỗi tạm thời thứ 2 (`currentRetryCount = 1 < 3`) [SH-CONSUMER-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0014 |
| 3 | **Tên kiểm thử** | `CanRetry` trả về `true` ở lần lỗi tạm thời thứ 2 (`currentRetryCount = 1 < 3`) [SH-CONSUMER-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: HttpRequestException('Timeout'), currentRetryCount = 1. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | HttpRequestException('Timeout'), currentRetryCount = 1 |
| 8 | **Kết quả mong đợi** | Trả về `true` (cho phép retry lần 2). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. SH-CONSUMER-0015 — `CanRetry` trả về `true` ở lần lỗi tạm thời thứ 3 (`currentRetryCount = 2 < 3`) [SH-CONSUMER-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0015 |
| 3 | **Tên kiểm thử** | `CanRetry` trả về `true` ở lần lỗi tạm thời thứ 3 (`currentRetryCount = 2 < 3`) [SH-CONSUMER-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: TimeoutException(), currentRetryCount = 2. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | TimeoutException(), currentRetryCount = 2 |
| 8 | **Kết quả mong đợi** | Trả về `true` (cho phép retry lần 3 cuối cùng). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. SH-CONSUMER-0016 — `CanRetry` trả về `false` ở lần giao thứ 4 khi đã cạn 3 lần retry (`currentRetryCount = 3`, `maxRetries = 3`) [SH-CONSUMER-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0016 |
| 3 | **Tên kiểm thử** | `CanRetry` trả về `false` ở lần giao thứ 4 khi đã cạn 3 lần retry (`currentRetryCount = 3`, `maxRetries = 3`) [SH-CONSUMER-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: TimeoutException(), currentRetryCount = 3. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | TimeoutException(), currentRetryCount = 3 |
| 8 | **Kết quả mong đợi** | `3 < 3` là `false` -> ngừng retry để đẩy sang Dead-Letter Queue. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. SH-CONSUMER-0017 — `CanRetry` trả về `false` khi `currentRetryCount` vượt xa ngưỡng (`99`) [SH-CONSUMER-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0017 |
| 3 | **Tên kiểm thử** | `CanRetry` trả về `false` khi `currentRetryCount` vượt xa ngưỡng (`99`) [SH-CONSUMER-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: Exception(), currentRetryCount = 99. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | Exception(), currentRetryCount = 99 |
| 8 | **Kết quả mong đợi** | Trả về `false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. SH-CONSUMER-0018 — `CanRetry` hỗ trợ cấu hình `maxRetries = 0` (tắt hoàn toàn retry cho consumer đặc biệt) [SH-CONSUMER-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0018 |
| 3 | **Tên kiểm thử** | `CanRetry` hỗ trợ cấu hình `maxRetries = 0` (tắt hoàn toàn retry cho consumer đặc biệt) [SH-CONSUMER-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: Exception(), currentRetryCount = 0, maxRetries = 0. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | Exception(), currentRetryCount = 0, maxRetries = 0 |
| 8 | **Kết quả mong đợi** | `0 < 0` là `false` -> trả về `false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. SH-CONSUMER-0019 — `CanRetry` hỗ trợ ngưỡng tùy chỉnh `maxRetries = 5` (`count=4 -> true`, `count=5 -> false`) [SH-CONSUMER-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0019 |
| 3 | **Tên kiểm thử** | `CanRetry` hỗ trợ ngưỡng tùy chỉnh `maxRetries = 5` (`count=4 -> true`, `count=5 -> false`) [SH-CONSUMER-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: Exception(), currentRetryCount = 4 vs 5, maxRetries = 5. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | Exception(), currentRetryCount = 4 vs 5, maxRetries = 5 |
| 8 | **Kết quả mong đợi** | `count=4` trả `true`; `count=5` trả `false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. SH-CONSUMER-0020 — Tính hữu hạn khi header `x-retry-count` bị âm (`-1`): tăng dần tới `3` và kết thúc không lặp vô tận [SH-CONSUMER-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0020 |
| 3 | **Tên kiểm thử** | Tính hữu hạn khi header `x-retry-count` bị âm (`-1`): tăng dần tới `3` và kết thúc không lặp vô tận [SH-CONSUMER-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đơn vị bộ quy tắc đọc đếm số lần thử lại và quyết định retry của `DeliveryRetryPolicy`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị tham số đầu vào cho `DeliveryRetryPolicy`: currentRetryCount = -1 -> 0 -> 1 -> 2 -> 3. 2) Gọi `ReadRetryCount` hoặc `CanRetry`. 3) Đối chiếu kết quả boolean / số nguyên trả về. |
| 7 | **Dữ liệu để kiểm thử** | currentRetryCount = -1 -> 0 -> 1 -> 2 -> 3 |
| 8 | **Kết quả mong đợi** | Tại `-1..2` trả `true`, khi tăng chạm `3` trả `false` (hữu hạn tối đa 4 bước). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/DeliveryRetryPolicy.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. SH-CONSUMER-0021 — Bất biến hằng số gốc `MessagingConstants`: `ExchangeName = "jamesthew.events"`, `DefaultSchemaVersion = 1`, `MaxRetryAttempts = 3` [SH-CONSUMER-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0021 |
| 3 | **Tên kiểm thử** | Bất biến hằng số gốc `MessagingConstants`: `ExchangeName = "jamesthew.events"`, `DefaultSchemaVersion = 1`, `MaxRetryAttempts = 3` [SH-CONSUMER-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm toán hợp đồng hằng số định tuyến, header và hàng đợi dùng chung giữa các microservice. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc trực tiếp các hằng số compile-time bằng reflection / assertion: ExchangeName, DefaultSchemaVersion, MaxRetryAttempts. 2) Kiểm tra giá trị chuỗi, số lượng phần tử và tính không đụng độ. |
| 7 | **Dữ liệu để kiểm thử** | ExchangeName, DefaultSchemaVersion, MaxRetryAttempts |
| 8 | **Kết quả mong đợi** | Ba hằng số khớp chính xác `"jamesthew.events"`, `1`, và `3`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs; shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. SH-CONSUMER-0022 — Bất biến bộ 4 tên header chuẩn trong `MessagingConstants.Headers` [SH-CONSUMER-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0022 |
| 3 | **Tên kiểm thử** | Bất biến bộ 4 tên header chuẩn trong `MessagingConstants.Headers` [SH-CONSUMER-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm toán hợp đồng hằng số định tuyến, header và hàng đợi dùng chung giữa các microservice. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc trực tiếp các hằng số compile-time bằng reflection / assertion: RetryCount, SchemaVersion, EventType, Producer. 2) Kiểm tra giá trị chuỗi, số lượng phần tử và tính không đụng độ. |
| 7 | **Dữ liệu để kiểm thử** | RetryCount, SchemaVersion, EventType, Producer |
| 8 | **Kết quả mong đợi** | Khớp chính xác `x-retry-count`, `x-schema-version`, `x-event-type`, `x-producer` (chữ thường kebab-case). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs; shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. SH-CONSUMER-0023 — Tính đầy đủ và không trùng lặp của toàn bộ 11 `MessagingConstants.RoutingKeys` [SH-CONSUMER-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0023 |
| 3 | **Tên kiểm thử** | Tính đầy đủ và không trùng lặp của toàn bộ 11 `MessagingConstants.RoutingKeys` [SH-CONSUMER-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm toán hợp đồng hằng số định tuyến, header và hàng đợi dùng chung giữa các microservice. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc trực tiếp các hằng số compile-time bằng reflection / assertion: 11 hằng số trong `MessagingConstants.RoutingKeys`. 2) Kiểm tra giá trị chuỗi, số lượng phần tử và tính không đụng độ. |
| 7 | **Dữ liệu để kiểm thử** | 11 hằng số trong `MessagingConstants.RoutingKeys` |
| 8 | **Kết quả mong đợi** | Tập 11 giá trị phân biệt 100%: `subscription.activated`, `subscription.expired`, `recipe.published`, `tip.published`, `contest.created`, `contest.announced`, `contest.vote.casted`, `feedback.submitted`, `feedback.deleted`, `recipe.shared`, `media.uploaded`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs; shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. SH-CONSUMER-0024 — Tính tách biệt không đụng độ của 4 bộ Queue + DLX + DLQ trong `MessagingConstants.Queues` [SH-CONSUMER-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0024 |
| 3 | **Tên kiểm thử** | Tính tách biệt không đụng độ của 4 bộ Queue + DLX + DLQ trong `MessagingConstants.Queues` [SH-CONSUMER-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm toán hợp đồng hằng số định tuyến, header và hàng đợi dùng chung giữa các microservice. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc trực tiếp các hằng số compile-time bằng reflection / assertion: Notification, BackendSubscription, BackendContest, CatalogSync + `.dlx`/`.dlq`. 2) Kiểm tra giá trị chuỗi, số lượng phần tử và tính không đụng độ. |
| 7 | **Dữ liệu để kiểm thử** | Notification, BackendSubscription, BackendContest, CatalogSync + `.dlx`/`.dlq` |
| 8 | **Kết quả mong đợi** | Toàn bộ 12 chuỗi tên queue/DLX phân biệt hoàn toàn, tuân thủ quy ước `<queue>.dlx` và `<queue>.dlq`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs; shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. SH-CONSUMER-0025 — Đồng bộ hằng số exchange giữa `MessagingConstants.ExchangeName` và `AppConstants.RabbitMq` [SH-CONSUMER-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0025 |
| 3 | **Tên kiểm thử** | Đồng bộ hằng số exchange giữa `MessagingConstants.ExchangeName` và `AppConstants.RabbitMq` [SH-CONSUMER-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm toán hợp đồng hằng số định tuyến, header và hàng đợi dùng chung giữa các microservice. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Contract & Unit Test cô lập trên .NET 10 SDK (`xUnit` + `System.Text.Json` + `System.Security.Cryptography`); tham chiếu trực tiếp assembly `JamesThew.Shared.Contracts` (`net10.0`); bộ dữ liệu UTF-8 cố định, đồng hồ UTC giả lập và kiểm chứng bất biến kiểu dữ liệu không phụ thuộc mạng hay dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Đọc trực tiếp các hằng số compile-time bằng reflection / assertion: MessagingConstants.ExchangeName vs AppConstants.RabbitMq.EventsExchange & ChefRecipePubSubExchange. 2) Kiểm tra giá trị chuỗi, số lượng phần tử và tính không đụng độ. |
| 7 | **Dữ liệu để kiểm thử** | MessagingConstants.ExchangeName vs AppConstants.RabbitMq.EventsExchange & ChefRecipePubSubExchange |
| 8 | **Kết quả mong đợi** | `EventsExchange == "jamesthew.events"` khớp tuyệt đối `MessagingConstants.ExchangeName`; exchange VIP riêng `jamesthew.chef.recipe.pubsub` không xung đột tên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs; shared/JamesThew.Shared.Contracts/Constants/AppConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. SH-CONSUMER-0026 — Khi `RabbitMQ:Enabled = false`, consumer gọi `OnReadyStateChanged(false)`, ghi log Information và thoát ngay [SH-CONSUMER-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0026 |
| 3 | **Tên kiểm thử** | Khi `RabbitMQ:Enabled = false`, consumer gọi `OnReadyStateChanged(false)`, ghi log Information và thoát ngay [SH-CONSUMER-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: {"RabbitMQ:Enabled": "false"}. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | {"RabbitMQ:Enabled": "false"} |
| 8 | **Kết quả mong đợi** | `OnReadyStateChanged(false)` được gọi đúng 1 lần; không mở TCP tới cổng 5672; log ghi rõ `QueueName` không chạy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. SH-CONSUMER-0027 — Trình tự khai báo topology chuẩn khi khởi động: Main Exchange -> DLX (`topic`, durable) -> DLQ -> Bind DLQ với `"#"` [SH-CONSUMER-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0027 |
| 3 | **Tên kiểm thử** | Trình tự khai báo topology chuẩn khi khởi động: Main Exchange -> DLX (`topic`, durable) -> DLQ -> Bind DLQ với `"#"` [SH-CONSUMER-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: QueueName='notification.events', DLX='notification.events.dlx', DLQ='notification.events.dlq'. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | QueueName='notification.events', DLX='notification.events.dlx', DLQ='notification.events.dlq' |
| 8 | **Kết quả mong đợi** | Cả `jamesthew.events` và `notification.events.dlx` đều được khai báo `topic, durable: true, autoDelete: false`; `notification.events.dlq` được bind vào DLX bằng khóa đại diện `"#"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. SH-CONSUMER-0028 — Khai báo hàng đợi chính bền vững kèm tham số `x-dead-letter-exchange = DeadLetterExchange` [SH-CONSUMER-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0028 |
| 3 | **Tên kiểm thử** | Khai báo hàng đợi chính bền vững kèm tham số `x-dead-letter-exchange = DeadLetterExchange` [SH-CONSUMER-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: DeclareMainQueueWithFallbackAsync on clean broker. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | DeclareMainQueueWithFallbackAsync on clean broker |
| 8 | **Kết quả mong đợi** | `QueueDeclareAsync` tạo queue với `durable: true, exclusive: false, autoDelete: false` và `arguments["x-dead-letter-exchange"] == DeadLetterExchange`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. SH-CONSUMER-0029 — Vòng lặp gắn kết đa mẫu `BindingPatterns` lên exchange `jamesthew.events` [SH-CONSUMER-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0029 |
| 3 | **Tên kiểm thử** | Vòng lặp gắn kết đa mẫu `BindingPatterns` lên exchange `jamesthew.events` [SH-CONSUMER-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: BindingPatterns = ['subscription.activated', 'subscription.expired']. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | BindingPatterns = ['subscription.activated', 'subscription.expired'] |
| 8 | **Kết quả mong đợi** | `QueueBindAsync` được gọi đầy đủ cho từng pattern trong `BindingPatterns` tới `jamesthew.events`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. SH-CONSUMER-0030 — Khai báo lặp lại (Idempotent Re-declare) cùng `BindingPatterns` khi consumer kết nối lại không gây lỗi [SH-CONSUMER-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0030 |
| 3 | **Tên kiểm thử** | Khai báo lặp lại (Idempotent Re-declare) cùng `BindingPatterns` khi consumer kết nối lại không gây lỗi [SH-CONSUMER-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: 2 lần khởi động liên tiếp trên cùng broker đã có sẵn queue & bindings. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | 2 lần khởi động liên tiếp trên cùng broker đã có sẵn queue & bindings |
| 8 | **Kết quả mong đợi** | Lần thứ 2 khớp cấu hình DLX hiện có, hoàn tất không phát sinh lỗi `406` hay nhân đôi message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. SH-CONSUMER-0031 — Cấu hình QoS công bằng mặc định `BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false)` [SH-CONSUMER-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0031 |
| 3 | **Tên kiểm thử** | Cấu hình QoS công bằng mặc định `BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false)` [SH-CONSUMER-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: Default virtual `PrefetchCount => 1`. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | Default virtual `PrefetchCount => 1` |
| 8 | **Kết quả mong đợi** | Broker chỉ giao tối đa 1 message chưa ACK tại một thời điểm cho mỗi consumer instance. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. SH-CONSUMER-0032 — Lớp con ghi đè `protected virtual ushort PrefetchCount => 10` được áp dụng vào `BasicQosAsync` [SH-CONSUMER-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0032 |
| 3 | **Tên kiểm thử** | Lớp con ghi đè `protected virtual ushort PrefetchCount => 10` được áp dụng vào `BasicQosAsync` [SH-CONSUMER-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: Subclass overriding `PrefetchCount => 10`. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | Subclass overriding `PrefetchCount => 10` |
| 8 | **Kết quả mong đợi** | `BasicQosAsync` nhận chính xác `prefetchCount == 10, global == false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. SH-CONSUMER-0033 — Bắt đầu tiêu thụ với `autoAck: false` (chỉ xác nhận thủ công sau khi `HandleMessageAsync` thành công) [SH-CONSUMER-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0033 |
| 3 | **Tên kiểm thử** | Bắt đầu tiêu thụ với `autoAck: false` (chỉ xác nhận thủ công sau khi `HandleMessageAsync` thành công) [SH-CONSUMER-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: BasicConsumeAsync arguments inspection. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | BasicConsumeAsync arguments inspection |
| 8 | **Kết quả mong đợi** | `BasicConsumeAsync` được gọi với `autoAck: false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. SH-CONSUMER-0034 — Báo trạng thái sẵn sàng `OnReadyStateChanged(true)` CHỈ SAU KHI `BasicConsumeAsync` đã đăng ký thành công [SH-CONSUMER-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0034 |
| 3 | **Tên kiểm thử** | Báo trạng thái sẵn sàng `OnReadyStateChanged(true)` CHỈ SAU KHI `BasicConsumeAsync` đã đăng ký thành công [SH-CONSUMER-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: Spy recording exact call order of topology methods vs `OnReadyStateChanged`. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | Spy recording exact call order of topology methods vs `OnReadyStateChanged` |
| 8 | **Kết quả mong đợi** | `OnReadyStateChanged(true)` luôn đứng sau `ExchangeDeclare`, `QueueDeclare`, `QueueBind`, `BasicQos` và `BasicConsume`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. SH-CONSUMER-0035 — Đảm bảo khối `finally` luôn gọi `OnReadyStateChanged(false)` khi mất kết nối, gặp lỗi hoặc dừng host [SH-CONSUMER-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0035 |
| 3 | **Tên kiểm thử** | Đảm bảo khối `finally` luôn gọi `OnReadyStateChanged(false)` khi mất kết nối, gặp lỗi hoặc dừng host [SH-CONSUMER-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: Simulate mid-run disconnect after `OnReadyStateChanged(true)`. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | Simulate mid-run disconnect after `OnReadyStateChanged(true)` |
| 8 | **Kết quả mong đợi** | Ngay khi thoát khối `try`, `OnReadyStateChanged(false)` được gọi để health check phản ánh đúng trạng thái mất kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. SH-CONSUMER-0036 — Kiểm toán Senior QA (406 Recovery Tầng 1): Tự xóa và nâng cấp Legacy Queue rỗng/chưa có consumer để gắn DLX [SH-CONSUMER-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0036 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA (406 Recovery Tầng 1): Tự xóa và nâng cấp Legacy Queue rỗng/chưa có consumer để gắn DLX [SH-CONSUMER-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: Pre-existing durable queue `backend.contest-sync` WITHOUT `x-dead-letter-exchange`, 0 messages, 0 consumers. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | Pre-existing durable queue `backend.contest-sync` WITHOUT `x-dead-letter-exchange`, 0 messages, 0 consumers |
| 8 | **Kết quả mong đợi** | `QueueDeclareAsync` đầu ném `406 PRECONDITION_FAILED` -> đóng channel hỏng -> mở `recoveryChannel` -> `QueueDeleteAsync(ifUnused: true, ifEmpty: true)` thành công -> tạo lại queue CÓ `x-dead-letter-exchange` và ghi log `upgraded legacy queue`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Đối chiếu dòng 215-232 `RabbitMqTopicConsumerBase.cs`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. SH-CONSUMER-0037 — Kiểm toán Senior QA (406 Recovery Tầng 2): Gắn thụ động (`QueueDeclarePassiveAsync`) khi Legacy Queue đang chứa message tồn đọng [SH-CONSUMER-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0037 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA (406 Recovery Tầng 2): Gắn thụ động (`QueueDeclarePassiveAsync`) khi Legacy Queue đang chứa message tồn đọng [SH-CONSUMER-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: Pre-existing legacy queue WITHOUT DLX đang có sẵn 5 unread messages (`ifEmpty: true` từ chối xóa). 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | Pre-existing legacy queue WITHOUT DLX đang có sẵn 5 unread messages (`ifEmpty: true` từ chối xóa) |
| 8 | **Kết quả mong đợi** | `QueueDeleteAsync` ném `OperationInterruptedException` -> đóng `recoveryChannel` -> mở `passiveChannel` -> `QueueDeclarePassiveAsync` thành công, ghi log Warning và tiêu thụ hết 5 message cũ mà KHÔNG làm mất dữ liệu! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Đối chiếu dòng 234-245 `RabbitMqTopicConsumerBase.cs`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. SH-CONSUMER-0038 — Kiểm toán Senior QA (Hệ quả Passive Legacy Queue): `BasicNack(requeue: false)` trên queue không có DLX sẽ hủy message thay vì vào DLQ [SH-CONSUMER-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0038 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA (Hệ quả Passive Legacy Queue): `BasicNack(requeue: false)` trên queue không có DLX sẽ hủy message thay vì vào DLQ [SH-CONSUMER-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: Consumer đang chạy ở chế độ Tầng 2 Passive Fallback trên legacy queue không có DLX; gửi 1 poison JSON. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | Consumer đang chạy ở chế độ Tầng 2 Passive Fallback trên legacy queue không có DLX; gửi 1 poison JSON |
| 8 | **Kết quả mong đợi** | `BasicNackAsync(requeue: false)` được gọi, queue chính giải phóng poison message không bị kẹt vòng lặp, nhưng `.dlq` rỗng do thiếu DLX — ghi nhận quy trình bảo trì xả queue để nâng cấp DLX. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Phát hiện vận hành quan trọng khi nâng cấp hệ thống cũ. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. SH-CONSUMER-0039 — Ngoại lệ `OperationInterruptedException` khác mã `406` (ví dụ `403 ACCESS_REFUSED`) KHÔNG kích hoạt nhánh xóa queue [SH-CONSUMER-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0039 |
| 3 | **Tên kiểm thử** | Ngoại lệ `OperationInterruptedException` khác mã `406` (ví dụ `403 ACCESS_REFUSED`) KHÔNG kích hoạt nhánh xóa queue [SH-CONSUMER-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: `QueueDeclareAsync` ném `OperationInterruptedException` với `ReplyCode == 403`. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | `QueueDeclareAsync` ném `OperationInterruptedException` với `ReplyCode == 403` |
| 8 | **Kết quả mong đợi** | Điều kiện `when (ex.ShutdownReason?.ReplyCode == 406)` trả `false`; không gọi `QueueDeleteAsync`; lỗi nổi lên vòng ngoài chờ 5s retry. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. SH-CONSUMER-0040 — Tự động thử lại mỗi 5 giây khi RabbitMQ chưa mở lúc consumer khởi động và chuyển sang `Ready = true` khi broker sống [SH-CONSUMER-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0040 |
| 3 | **Tên kiểm thử** | Tự động thử lại mỗi 5 giây khi RabbitMQ chưa mở lúc consumer khởi động và chuyển sang `Ready = true` khi broker sống [SH-CONSUMER-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: 2 lần đầu `CreateConnectionAsync` thất bại, lần 3 thành công. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | 2 lần đầu `CreateConnectionAsync` thất bại, lần 3 thành công |
| 8 | **Kết quả mong đợi** | Gọi `OnReadyStateChanged(false)` ở 2 lần lỗi, log warning retry 5s, và gọi `OnReadyStateChanged(true)` ngay khi lần 3 thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. SH-CONSUMER-0041 — Hủy kết nối chờ `Task.Delay(Timeout.Infinite, stoppingToken)` và đóng sạch channel/connection khi host dừng [SH-CONSUMER-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0041 |
| 3 | **Tên kiểm thử** | Hủy kết nối chờ `Task.Delay(Timeout.Infinite, stoppingToken)` và đóng sạch channel/connection khi host dừng [SH-CONSUMER-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: Consumer đang chạy ổn định (`Ready = true`) -> kích hoạt `stoppingToken.Cancel()`. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | Consumer đang chạy ổn định (`Ready = true`) -> kích hoạt `stoppingToken.Cancel()` |
| 8 | **Kết quả mong đợi** | Thoát `Task.Delay(Timeout.Infinite)` qua `catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)`, không ghi log lỗi, gọi `OnReadyStateChanged(false)` và đóng kết nối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. SH-CONSUMER-0042 — Khôi phục tiêu thụ tự động sau khi kết nối broker bị đóng từ phía server (connection reset) [SH-CONSUMER-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0042 |
| 3 | **Tên kiểm thử** | Khôi phục tiêu thụ tự động sau khi kết nối broker bị đóng từ phía server (connection reset) [SH-CONSUMER-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng quy trình khai báo topology, phục hồi tương thích ngược mã lỗi 406, QoS và quản lý vòng đời `RabbitMqTopicConsumerBase`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Chuẩn bị môi trường broker / channel spy theo kịch bản: Đóng cưỡng bức kết nối client từ RabbitMQ Management / proxy fault. 2) Khởi chạy consumer worker và theo dõi chuỗi lệnh AMQP cùng callback `OnReadyStateChanged`. 3) Kiểm tra cấu hình queue trên broker, nhật ký hệ thống và trạng thái sẵn sàng. |
| 7 | **Dữ liệu để kiểm thử** | Đóng cưỡng bức kết nối client từ RabbitMQ Management / proxy fault |
| 8 | **Kết quả mong đợi** | Consumer dọn dẹp kết nối cũ, chuyển trạng thái ready về `false` và kết nối lại trên vòng lặp bảo vệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. SH-CONSUMER-0043 — Xác minh bộ ba topology bền vững `notification.events` + `notification.events.dlx` + `notification.events.dlq` cho `NotificationEventConsumer` [SH-CONSUMER-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0043 |
| 3 | **Tên kiểm thử** | Xác minh bộ ba topology bền vững `notification.events` + `notification.events.dlx` + `notification.events.dlq` cho `NotificationEventConsumer` [SH-CONSUMER-0043] |
| 4 | **Mô tả kiểm thử** | Đảm bảo hằng số hàng đợi của `NotificationEventConsumer` trong `MessagingConstants.Queues` tạo đúng kiến trúc DLX/DLQ cô lập. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi động `NotificationEventConsumer` kế thừa `RabbitMqTopicConsumerBase` với `notification.events`, `notification.events.dlx`, `notification.events.dlq`. 2) Truy vấn metadata queue và binding từ broker. |
| 7 | **Dữ liệu để kiểm thử** | Queue=notification.events; DLX=notification.events.dlx; DLQ=notification.events.dlq |
| 8 | **Kết quả mong đợi** | `notification.events` có `x-dead-letter-exchange = notification.events.dlx`; `notification.events.dlq` bền vững và bind `"#"` vào `notification.events.dlx` không chồng lấn sang 3 consumer còn lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. SH-CONSUMER-0044 — Xác minh bộ ba topology bền vững `backend.subscription-sync` + `backend.subscription-sync.dlx` + `backend.subscription-sync.dlq` cho `SubscriptionSyncConsumer` [SH-CONSUMER-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0044 |
| 3 | **Tên kiểm thử** | Xác minh bộ ba topology bền vững `backend.subscription-sync` + `backend.subscription-sync.dlx` + `backend.subscription-sync.dlq` cho `SubscriptionSyncConsumer` [SH-CONSUMER-0044] |
| 4 | **Mô tả kiểm thử** | Đảm bảo hằng số hàng đợi của `SubscriptionSyncConsumer` trong `MessagingConstants.Queues` tạo đúng kiến trúc DLX/DLQ cô lập. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi động `SubscriptionSyncConsumer` kế thừa `RabbitMqTopicConsumerBase` với `backend.subscription-sync`, `backend.subscription-sync.dlx`, `backend.subscription-sync.dlq`. 2) Truy vấn metadata queue và binding từ broker. |
| 7 | **Dữ liệu để kiểm thử** | Queue=backend.subscription-sync; DLX=backend.subscription-sync.dlx; DLQ=backend.subscription-sync.dlq |
| 8 | **Kết quả mong đợi** | `backend.subscription-sync` có `x-dead-letter-exchange = backend.subscription-sync.dlx`; `backend.subscription-sync.dlq` bền vững và bind `"#"` vào `backend.subscription-sync.dlx` không chồng lấn sang 3 consumer còn lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. SH-CONSUMER-0045 — Xác minh bộ ba topology bền vững `backend.contest-sync` + `backend.contest-sync.dlx` + `backend.contest-sync.dlq` cho `ContestSyncConsumer` [SH-CONSUMER-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0045 |
| 3 | **Tên kiểm thử** | Xác minh bộ ba topology bền vững `backend.contest-sync` + `backend.contest-sync.dlx` + `backend.contest-sync.dlq` cho `ContestSyncConsumer` [SH-CONSUMER-0045] |
| 4 | **Mô tả kiểm thử** | Đảm bảo hằng số hàng đợi của `ContestSyncConsumer` trong `MessagingConstants.Queues` tạo đúng kiến trúc DLX/DLQ cô lập. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi động `ContestSyncConsumer` kế thừa `RabbitMqTopicConsumerBase` với `backend.contest-sync`, `backend.contest-sync.dlx`, `backend.contest-sync.dlq`. 2) Truy vấn metadata queue và binding từ broker. |
| 7 | **Dữ liệu để kiểm thử** | Queue=backend.contest-sync; DLX=backend.contest-sync.dlx; DLQ=backend.contest-sync.dlq |
| 8 | **Kết quả mong đợi** | `backend.contest-sync` có `x-dead-letter-exchange = backend.contest-sync.dlx`; `backend.contest-sync.dlq` bền vững và bind `"#"` vào `backend.contest-sync.dlx` không chồng lấn sang 3 consumer còn lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. SH-CONSUMER-0046 — Xác minh bộ ba topology bền vững `catalog.engagement-sync` + `catalog.engagement-sync.dlx` + `catalog.engagement-sync.dlq` cho `CatalogEngagementConsumer` [SH-CONSUMER-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0046 |
| 3 | **Tên kiểm thử** | Xác minh bộ ba topology bền vững `catalog.engagement-sync` + `catalog.engagement-sync.dlx` + `catalog.engagement-sync.dlq` cho `CatalogEngagementConsumer` [SH-CONSUMER-0046] |
| 4 | **Mô tả kiểm thử** | Đảm bảo hằng số hàng đợi của `CatalogEngagementConsumer` trong `MessagingConstants.Queues` tạo đúng kiến trúc DLX/DLQ cô lập. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi động `CatalogEngagementConsumer` kế thừa `RabbitMqTopicConsumerBase` với `catalog.engagement-sync`, `catalog.engagement-sync.dlx`, `catalog.engagement-sync.dlq`. 2) Truy vấn metadata queue và binding từ broker. |
| 7 | **Dữ liệu để kiểm thử** | Queue=catalog.engagement-sync; DLX=catalog.engagement-sync.dlx; DLQ=catalog.engagement-sync.dlq |
| 8 | **Kết quả mong đợi** | `catalog.engagement-sync` có `x-dead-letter-exchange = catalog.engagement-sync.dlx`; `catalog.engagement-sync.dlq` bền vững và bind `"#"` vào `catalog.engagement-sync.dlx` không chồng lấn sang 3 consumer còn lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. SH-CONSUMER-0047 — Khớp chính xác routing key `subscription.activated` tới `backend.subscription-sync` [SH-CONSUMER-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0047 |
| 3 | **Tên kiểm thử** | Khớp chính xác routing key `subscription.activated` tới `backend.subscription-sync` [SH-CONSUMER-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Pattern `subscription.activated` vs key `subscription.activated`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Pattern `subscription.activated` vs key `subscription.activated` |
| 8 | **Kết quả mong đợi** | Message được giao đúng 1 lần tới `backend.subscription-sync`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. SH-CONSUMER-0048 — Khớp đại diện một từ `subscription.*` nhận cả `subscription.activated` và `subscription.expired` [SH-CONSUMER-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0048 |
| 3 | **Tên kiểm thử** | Khớp đại diện một từ `subscription.*` nhận cả `subscription.activated` và `subscription.expired` [SH-CONSUMER-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Pattern `subscription.*`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Pattern `subscription.*` |
| 8 | **Kết quả mong đợi** | Cả hai sự kiện kích hoạt và hết hạn gói đều vào queue. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. SH-CONSUMER-0049 — Mẫu một từ `contest.*` nhận `contest.created`, `contest.announced` nhưng KHÔNG nhận `contest.vote.casted` (3 từ) [SH-CONSUMER-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0049 |
| 3 | **Tên kiểm thử** | Mẫu một từ `contest.*` nhận `contest.created`, `contest.announced` nhưng KHÔNG nhận `contest.vote.casted` (3 từ) [SH-CONSUMER-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Pattern `contest.*` vs `contest.vote.casted`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Pattern `contest.*` vs `contest.vote.casted` |
| 8 | **Kết quả mong đợi** | `contest.created` và `contest.announced` khớp; `contest.vote.casted` có 2 dấu chấm bị lọc bỏ đúng chuẩn AMQP topic. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. SH-CONSUMER-0050 — Mẫu đa từ `contest.#` nhận trọn bộ `contest.created`, `contest.announced` và `contest.vote.casted` [SH-CONSUMER-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0050 |
| 3 | **Tên kiểm thử** | Mẫu đa từ `contest.#` nhận trọn bộ `contest.created`, `contest.announced` và `contest.vote.casted` [SH-CONSUMER-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Pattern `contest.#`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Pattern `contest.#` |
| 8 | **Kết quả mong đợi** | Cả 3 sự kiện cuộc thi (2 từ và 3 từ) đều được giao tới queue. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. SH-CONSUMER-0051 — Mẫu `feedback.*` nhận `feedback.submitted` và `feedback.deleted` cho `catalog.engagement-sync` [SH-CONSUMER-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0051 |
| 3 | **Tên kiểm thử** | Mẫu `feedback.*` nhận `feedback.submitted` và `feedback.deleted` cho `catalog.engagement-sync` [SH-CONSUMER-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Patterns `['feedback.*', 'recipe.shared']`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Patterns `['feedback.*', 'recipe.shared']` |
| 8 | **Kết quả mong đợi** | Queue engagement của Catalog nhận đủ 3 sự kiện tương tác cộng đồng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. SH-CONSUMER-0052 — Cách ly topic: sự kiện `media.uploaded` KHÔNG bị giao nhầm sang `backend.subscription-sync` [SH-CONSUMER-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0052 |
| 3 | **Tên kiểm thử** | Cách ly topic: sự kiện `media.uploaded` KHÔNG bị giao nhầm sang `backend.subscription-sync` [SH-CONSUMER-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Publish `media.uploaded` while `backend.subscription-sync` binds `subscription.*`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Publish `media.uploaded` while `backend.subscription-sync` binds `subscription.*` |
| 8 | **Kết quả mong đợi** | `backend.subscription-sync` nhận 0 message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. SH-CONSUMER-0053 — Cách ly topic: sự kiện `recipe.published` KHÔNG bị giao nhầm sang `backend.contest-sync` [SH-CONSUMER-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0053 |
| 3 | **Tên kiểm thử** | Cách ly topic: sự kiện `recipe.published` KHÔNG bị giao nhầm sang `backend.contest-sync` [SH-CONSUMER-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Publish `recipe.published` while `backend.contest-sync` binds `contest.*`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Publish `recipe.published` while `backend.contest-sync` binds `contest.*` |
| 8 | **Kết quả mong đợi** | `backend.contest-sync` nhận 0 message. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. SH-CONSUMER-0054 — Fan-out đồng thời sự kiện `contest.announced` tới CẢ `notification.events` VÀ `backend.contest-sync` [SH-CONSUMER-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0054 |
| 3 | **Tên kiểm thử** | Fan-out đồng thời sự kiện `contest.announced` tới CẢ `notification.events` VÀ `backend.contest-sync` [SH-CONSUMER-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: 2 consumers cùng bind `contest.announced` trên 2 queue riêng. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | 2 consumers cùng bind `contest.announced` trên 2 queue riêng |
| 8 | **Kết quả mong đợi** | Mỗi queue nhận 1 bản sao độc lập để Notification gửi thông báo còn Backend đồng bộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. SH-CONSUMER-0055 — Fan-out đồng thời sự kiện `subscription.activated` tới CẢ `notification.events` VÀ `backend.subscription-sync` [SH-CONSUMER-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0055 |
| 3 | **Tên kiểm thử** | Fan-out đồng thời sự kiện `subscription.activated` tới CẢ `notification.events` VÀ `backend.subscription-sync` [SH-CONSUMER-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: 2 consumers cùng bind `subscription.activated`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | 2 consumers cùng bind `subscription.activated` |
| 8 | **Kết quả mong đợi** | Cả hai dịch vụ đều nhận và xử lý độc lập không tranh chấp ACK. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. SH-CONSUMER-0056 — Mẫu đại diện toàn phần `#` trên `DeadLetterQueue` bắt mọi routing key bị `BasicNack(requeue: false)` [SH-CONSUMER-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0056 |
| 3 | **Tên kiểm thử** | Mẫu đại diện toàn phần `#` trên `DeadLetterQueue` bắt mọi routing key bị `BasicNack(requeue: false)` [SH-CONSUMER-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Nack messages with keys `recipe.published`, `contest.vote.casted`, `notification.events`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Nack messages with keys `recipe.published`, `contest.vote.casted`, `notification.events` |
| 8 | **Kết quả mong đợi** | Tất cả message bị từ chối đều đi qua DLX vào đúng DLQ nhờ binding `#`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. SH-CONSUMER-0057 — Gắn nhiều pattern trùng phủ (`contest.*` và `contest.created`) trên cùng 1 queue chỉ giao 1 bản sao duy nhất [SH-CONSUMER-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0057 |
| 3 | **Tên kiểm thử** | Gắn nhiều pattern trùng phủ (`contest.*` và `contest.created`) trên cùng 1 queue chỉ giao 1 bản sao duy nhất [SH-CONSUMER-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Single queue bound with both `contest.*` and `contest.created`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Single queue bound with both `contest.*` and `contest.created` |
| 8 | **Kết quả mong đợi** | RabbitMQ khử trùng theo đích queue, giao đúng 1 bản tin `contest.created` (không nhân đôi). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. SH-CONSUMER-0058 — Phân biệt hoa-thường trên AMQP topic:發 `SUBSCRIPTION.ACTIVATED` viết hoa không khớp pattern `subscription.*` [SH-CONSUMER-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0058 |
| 3 | **Tên kiểm thử** | Phân biệt hoa-thường trên AMQP topic:發 `SUBSCRIPTION.ACTIVATED` viết hoa không khớp pattern `subscription.*` [SH-CONSUMER-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Publish `SUBSCRIPTION.ACTIVATED`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Publish `SUBSCRIPTION.ACTIVATED` |
| 8 | **Kết quả mong đợi** | Không khớp binding chữ thường `subscription.*`, xác nhận chuẩn chữ thường của `MessagingConstants.RoutingKeys`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. SH-CONSUMER-0059 — Sự kiện `tip.published` định tuyến chính xác tới `notification.events` mà không chạm `catalog.engagement-sync` [SH-CONSUMER-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0059 |
| 3 | **Tên kiểm thử** | Sự kiện `tip.published` định tuyến chính xác tới `notification.events` mà không chạm `catalog.engagement-sync` [SH-CONSUMER-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Publish `tip.published`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Publish `tip.published` |
| 8 | **Kết quả mong đợi** | Chỉ `notification.events` nhận; `catalog.engagement-sync` giữ mức 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. SH-CONSUMER-0060 — Sự kiện `recipe.shared` định tuyến tới `catalog.engagement-sync` để cộng dồn lượt chia sẻ [SH-CONSUMER-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0060 |
| 3 | **Tên kiểm thử** | Sự kiện `recipe.shared` định tuyến tới `catalog.engagement-sync` để cộng dồn lượt chia sẻ [SH-CONSUMER-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng ma trận định tuyến AMQP Topic Exchange trên `jamesthew.events` giữa các consumer trong hệ sinh thái. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khai báo exchange `jamesthew.events` và gắn các queue theo cấu hình pattern kiểm thử. 2) Phát sự kiện qua kịch bản: Publish `recipe.shared`. 3) Đếm và kiểm tra nội dung message tại từng queue liên quan. |
| 7 | **Dữ liệu để kiểm thử** | Publish `recipe.shared` |
| 8 | **Kết quả mong đợi** | `catalog.engagement-sync` nhận chính xác bản tin `recipe.shared`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Contracts/Messaging/MessagingConstants.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. SH-CONSUMER-0061 — Xử lý thành công ngay lần giao đầu tiên: gọi `BasicAckAsync(deliveryTag, multiple: false)` đúng 1 lần [SH-CONSUMER-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0061 |
| 3 | **Tên kiểm thử** | Xử lý thành công ngay lần giao đầu tiên: gọi `BasicAckAsync(deliveryTag, multiple: false)` đúng 1 lần [SH-CONSUMER-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Valid event `recipe.published`; `HandleMessageAsync` hoàn tất bình thường. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Valid event `recipe.published`; `HandleMessageAsync` hoàn tất bình thường |
| 8 | **Kết quả mong đợi** | `BasicAckAsync` được gọi 1 lần với `multiple: false`; 0 lệnh republish retry; 0 lệnh `BasicNackAsync`; DLQ rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. SH-CONSUMER-0062 — Truyền an toàn `MessageId = null` xuống `HandleMessageAsync` khi producer ngoài không gắn `BasicProperties.MessageId` [SH-CONSUMER-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0062 |
| 3 | **Tên kiểm thử** | Truyền an toàn `MessageId = null` xuống `HandleMessageAsync` khi producer ngoài không gắn `BasicProperties.MessageId` [SH-CONSUMER-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Delivery với `BasicProperties.MessageId == null`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Delivery với `BasicProperties.MessageId == null` |
| 8 | **Kết quả mong đợi** | `HandleMessageAsync` nhận tham số `messageId == null` không lỗi, kết hợp `ResolveEventId` tính SHA-256 và `BasicAckAsync` thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. SH-CONSUMER-0063 — Bảo toàn `delivery.RoutingKey` gốc (`"recipe.published"`) ở lần giao đầu tiên từ exchange `jamesthew.events` [SH-CONSUMER-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0063 |
| 3 | **Tên kiểm thử** | Bảo toàn `delivery.RoutingKey` gốc (`"recipe.published"`) ở lần giao đầu tiên từ exchange `jamesthew.events` [SH-CONSUMER-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Initial delivery from `jamesthew.events` with key `recipe.published`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Initial delivery from `jamesthew.events` with key `recipe.published` |
| 8 | **Kết quả mong đợi** | `HandleMessageAsync` nhận tham số `routingKey == "recipe.published"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. SH-CONSUMER-0064 — Kiểm toán Senior QA (Phát hiện Nghiêm trọng dòng 129 & 172-175): Đổi `delivery.RoutingKey` thành `QueueName` khi Republish Retry qua Default Exchange! [SH-CONSUMER-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0064 |
| 3 | **Tên kiểm thử** | Kiểm toán Senior QA (Phát hiện Nghiêm trọng dòng 129 & 172-175): Đổi `delivery.RoutingKey` thành `QueueName` khi Republish Retry qua Default Exchange! [SH-CONSUMER-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Attempt 1 (`recipe.published`) ném `TimeoutException` -> republish tới `exchange: "", routingKey: "notification.events"` -> Attempt 2 giao lại vào `HandleMessageAsync`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 1 (`recipe.published`) ném `TimeoutException` -> republish tới `exchange: "", routingKey: "notification.events"` -> Attempt 2 giao lại vào `HandleMessageAsync` |
| 8 | **Kết quả mong đợi** | Ghi nhận chính xác: ở Attempt 2, `delivery.RoutingKey` bị RabbitMQ gán thành `"notification.events"` (tên queue đích của default exchange) trong khi `BasicProperties.Type` giữ `"recipe.published"`, và dòng 129 truyền thẳng `delivery.RoutingKey` vào `HandleMessageAsync` (nếu Attempt 2 lỗi tiếp, dòng 160 ghi đè luôn `x-event-type = "notification.events"`!). Đề xuất vá dòng 129: ưu tiên `delivery.BasicProperties?.Type` hoặc header `x-event-type` trước `delivery.RoutingKey`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Phát hiện kiểm toán mã nguồn cực kỳ quan trọng tại `RabbitMqTopicConsumerBase.cs` dòng 129-133 & 160-178! Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. SH-CONSUMER-0065 — Kiểm chứng bảo toàn `BasicProperties.Type` giữ nguyên routing key gốc xuyên suốt cả 3 lần retry republish [SH-CONSUMER-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0065 |
| 3 | **Tên kiểm thử** | Kiểm chứng bảo toàn `BasicProperties.Type` giữ nguyên routing key gốc xuyên suốt cả 3 lần retry republish [SH-CONSUMER-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Dòng 167: `Type = delivery.BasicProperties?.Type ?? delivery.RoutingKey` qua 3 chu kỳ retry. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Dòng 167: `Type = delivery.BasicProperties?.Type ?? delivery.RoutingKey` qua 3 chu kỳ retry |
| 8 | **Kết quả mong đợi** | Ở cả 3 lần republish retry và khi rơi vào DLQ, trường `BasicProperties.Type` luôn giữ nguyên giá trị gốc `"recipe.published"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Cơ sở để khôi phục loại sự kiện chính xác khi sửa lỗi dòng 129. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. SH-CONSUMER-0066 — Cô lập retry nội bộ hàng đợi (Sibling Isolation): Republish vào `exchange: ""` KHÔNG làm consumer anh em nhận lặp sự kiện [SH-CONSUMER-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0066 |
| 3 | **Tên kiểm thử** | Cô lập retry nội bộ hàng đợi (Sibling Isolation): Republish vào `exchange: ""` KHÔNG làm consumer anh em nhận lặp sự kiện [SH-CONSUMER-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Fan-out `subscription.activated` tới `notification.events` (xử lý OK) và `backend.subscription-sync` (lỗi tạm thời -> retry). 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Fan-out `subscription.activated` tới `notification.events` (xử lý OK) và `backend.subscription-sync` (lỗi tạm thời -> retry) |
| 8 | **Kết quả mong đợi** | `backend.subscription-sync` tự gửi lại vào chính queue của nó qua default exchange `""`; `notification.events` KHÔNG bị nhận lại bản tin retry nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. SH-CONSUMER-0067 — Độ trễ backoff tuyến tính lần retry thứ 1: `250 * (0 + 1) = 250ms` và tăng `x-retry-count` lên `1` [SH-CONSUMER-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0067 |
| 3 | **Tên kiểm thử** | Độ trễ backoff tuyến tính lần retry thứ 1: `250 * (0 + 1) = 250ms` và tăng `x-retry-count` lên `1` [SH-CONSUMER-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Attempt 1 (`x-retry-count` chưa có -> 0) ném `TimeoutException`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 1 (`x-retry-count` chưa có -> 0) ném `TimeoutException` |
| 8 | **Kết quả mong đợi** | Consumer chờ `~250ms`, phát bản tin mới có `Headers["x-retry-count"] == 1`, sau đó `BasicAckAsync` bản tin gốc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. SH-CONSUMER-0068 — Độ trễ backoff tuyến tính lần retry thứ 2: `250 * (1 + 1) = 500ms` và tăng `x-retry-count` lên `2` [SH-CONSUMER-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0068 |
| 3 | **Tên kiểm thử** | Độ trễ backoff tuyến tính lần retry thứ 2: `250 * (1 + 1) = 500ms` và tăng `x-retry-count` lên `2` [SH-CONSUMER-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Attempt 2 (`x-retry-count = 1`) ném `TimeoutException`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 2 (`x-retry-count = 1`) ném `TimeoutException` |
| 8 | **Kết quả mong đợi** | Consumer chờ `~500ms`, phát bản tin mới có `Headers["x-retry-count"] == 2`, rồi `BasicAckAsync` bản tin thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. SH-CONSUMER-0069 — Độ trễ backoff tuyến tính lần retry thứ 3: `250 * (2 + 1) = 750ms` và tăng `x-retry-count` lên `3` [SH-CONSUMER-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0069 |
| 3 | **Tên kiểm thử** | Độ trễ backoff tuyến tính lần retry thứ 3: `250 * (2 + 1) = 750ms` và tăng `x-retry-count` lên `3` [SH-CONSUMER-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Attempt 3 (`x-retry-count = 2`) ném `TimeoutException`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 3 (`x-retry-count = 2`) ném `TimeoutException` |
| 8 | **Kết quả mong đợi** | Consumer chờ `~750ms`, phát bản tin mới có `Headers["x-retry-count"] == 3`, rồi `BasicAckAsync` bản tin thứ 3. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. SH-CONSUMER-0070 — Lần thất bại thứ 4 (`x-retry-count = 3` cạn quota `MaxRetryAttempts = 3`): gọi `BasicNackAsync(requeue: false)` chuyển thẳng sang DLQ [SH-CONSUMER-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0070 |
| 3 | **Tên kiểm thử** | Lần thất bại thứ 4 (`x-retry-count = 3` cạn quota `MaxRetryAttempts = 3`): gọi `BasicNackAsync(requeue: false)` chuyển thẳng sang DLQ [SH-CONSUMER-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Attempt 4 (`x-retry-count = 3`) vẫn ném `TimeoutException`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 4 (`x-retry-count = 3`) vẫn ném `TimeoutException` |
| 8 | **Kết quả mong đợi** | `CanRetry` trả `false`; KHÔNG chờ backoff, KHÔNG republish; gọi `BasicNackAsync(deliveryTag, multiple: false, requeue: false)` đẩy bản tin sang `.dlq` với `x-retry-count == 3`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. SH-CONSUMER-0071 — Hồi phục thành công ở lần thử thứ 3 (`x-retry-count = 2`): `BasicAckAsync` hoàn tất và DLQ hoàn toàn rỗng [SH-CONSUMER-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0071 |
| 3 | **Tên kiểm thử** | Hồi phục thành công ở lần thử thứ 3 (`x-retry-count = 2`): `BasicAckAsync` hoàn tất và DLQ hoàn toàn rỗng [SH-CONSUMER-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Attempts 1 & 2 lỗi SQL tạm thời; Attempt 3 SQL sống lại xử lý thành công. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Attempts 1 & 2 lỗi SQL tạm thời; Attempt 3 SQL sống lại xử lý thành công |
| 8 | **Kết quả mong đợi** | Tổng cộng 3 lần gọi `HandleMessageAsync`; lần 3 gọi `BasicAckAsync`; queue chính và DLQ cuối cùng đều có 0 message tồn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. SH-CONSUMER-0072 — Poison JSON (`JsonException` từ `IntegrationEventSerializer.Deserialize`): chuyển thẳng sang DLQ ngay lần đầu với `0` lần retry [SH-CONSUMER-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0072 |
| 3 | **Tên kiểm thử** | Poison JSON (`JsonException` từ `IntegrationEventSerializer.Deserialize`): chuyển thẳng sang DLQ ngay lần đầu với `0` lần retry [SH-CONSUMER-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Payload hỏng `{"payload":null}` hoặc `{"broken":`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Payload hỏng `{"payload":null}` hoặc `{"broken":` |
| 8 | **Kết quả mong đợi** | `HandleMessageAsync` ném `JsonException` -> `CanRetry` trả `false` ngay ở `retryCount = 0` -> gọi `BasicNackAsync(requeue: false)` -> bản tin nằm trong `.dlq` chỉ sau 1 lần xử lý. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. SH-CONSUMER-0073 — Worker tiếp tục sống khỏe và xử lý ngay bản tin hợp lệ tiếp theo sau khi vừa đẩy 1 poison message sang DLQ [SH-CONSUMER-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0073 |
| 3 | **Tên kiểm thử** | Worker tiếp tục sống khỏe và xử lý ngay bản tin hợp lệ tiếp theo sau khi vừa đẩy 1 poison message sang DLQ [SH-CONSUMER-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Message #1 = JSON hỏng `"{{{` ; Message #2 = `TipPublishedEvent` hợp lệ. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Message #1 = JSON hỏng `"{{{` ; Message #2 = `TipPublishedEvent` hợp lệ |
| 8 | **Kết quả mong đợi** | Message #1 sang `.dlq`; worker không crash, lập tức tiêu thụ và ACK thành công Message #2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. SH-CONSUMER-0074 — Bảo toàn các header tùy chỉnh sẵn có (`x-schema-version`, `x-producer`, `x-correlation-id`) khi sao chép dictionary sang `retryProps` [SH-CONSUMER-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0074 |
| 3 | **Tên kiểm thử** | Bảo toàn các header tùy chỉnh sẵn có (`x-schema-version`, `x-producer`, `x-correlation-id`) khi sao chép dictionary sang `retryProps` [SH-CONSUMER-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Delivery gốc có `x-schema-version=1`, `x-producer='catalog'`, `x-correlation-id='corr-99'` gặp lỗi retry. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Delivery gốc có `x-schema-version=1`, `x-producer='catalog'`, `x-correlation-id='corr-99'` gặp lỗi retry |
| 8 | **Kết quả mong đợi** | Bản tin republish giữ nguyên cả 3 header gốc bên cạnh `x-retry-count = 1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. SH-CONSUMER-0075 — Khởi tạo mới dictionary `Headers` an toàn khi message gốc có `BasicProperties.Headers == null` [SH-CONSUMER-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0075 |
| 3 | **Tên kiểm thử** | Khởi tạo mới dictionary `Headers` an toàn khi message gốc có `BasicProperties.Headers == null` [SH-CONSUMER-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Delivery gốc có `BasicProperties.Headers == null` gặp lỗi tạm thời. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Delivery gốc có `BasicProperties.Headers == null` gặp lỗi tạm thời |
| 8 | **Kết quả mong đợi** | Nhánh `new Dictionary<string, object?>()` tạo mới bảng header chứa `x-retry-count = 1` và `x-event-type` không ném lỗi null. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. SH-CONSUMER-0076 — Bảo toàn `BasicProperties.MessageId` qua toàn bộ các bước retry republish và khi rơi vào DLQ [SH-CONSUMER-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0076 |
| 3 | **Tên kiểm thử** | Bảo toàn `BasicProperties.MessageId` qua toàn bộ các bước retry republish và khi rơi vào DLQ [SH-CONSUMER-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: MessageId = 'fixed-msg-777' thất bại cả 4 lần tới DLQ. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | MessageId = 'fixed-msg-777' thất bại cả 4 lần tới DLQ |
| 8 | **Kết quả mong đợi** | Bản tin nằm trong `.dlq` vẫn mang `BasicProperties.MessageId == "fixed-msg-777"` để hỗ trợ replay vận hành an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. SH-CONSUMER-0077 — Gán mặc định `ContentType = "application/json"` trên bản tin retry khi message gốc thiếu `ContentType` [SH-CONSUMER-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0077 |
| 3 | **Tên kiểm thử** | Gán mặc định `ContentType = "application/json"` trên bản tin retry khi message gốc thiếu `ContentType` [SH-CONSUMER-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Delivery gốc có `BasicProperties.ContentType == null` gặp lỗi retry. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Delivery gốc có `BasicProperties.ContentType == null` gặp lỗi retry |
| 8 | **Kết quả mong đợi** | `retryProps.ContentType` được điền `"application/json"` và `DeliveryMode == DeliveryModes.Persistent`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. SH-CONSUMER-0078 — Bản tin retry luôn đặt `DeliveryModes.Persistent` và `mandatory: false` trên default exchange [SH-CONSUMER-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0078 |
| 3 | **Tên kiểm thử** | Bản tin retry luôn đặt `DeliveryModes.Persistent` và `mandatory: false` trên default exchange [SH-CONSUMER-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Inspect `BasicPublishAsync` call arguments in retry path. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Inspect `BasicPublishAsync` call arguments in retry path |
| 8 | **Kết quả mong đợi** | `exchange == ""`, `routingKey == QueueName`, `mandatory == false`, `retryProps.DeliveryMode == DeliveryModes.Persistent`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. SH-CONSUMER-0079 — Bảo toàn nguyên vẹn mảng byte `delivery.Body` qua 3 lần republish retry không làm hỏng dữ liệu UTF-8 [SH-CONSUMER-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0079 |
| 3 | **Tên kiểm thử** | Bảo toàn nguyên vẹn mảng byte `delivery.Body` qua 3 lần republish retry không làm hỏng dữ liệu UTF-8 [SH-CONSUMER-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Payload tiếng Việt 16 KB thất bại 2 lần, thành công ở lần 3. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Payload tiếng Việt 16 KB thất bại 2 lần, thành công ở lần 3 |
| 8 | **Kết quả mong đợi** | Mảng byte `Body` ở lần 3 khớp từng byte (SHA-256 giống hệt) với lần phát đầu tiên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. SH-CONSUMER-0080 — Không gọi `BasicAckAsync` khi `channel.IsOpen == false` sau khi `HandleMessageAsync` hoàn tất [SH-CONSUMER-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0080 |
| 3 | **Tên kiểm thử** | Không gọi `BasicAckAsync` khi `channel.IsOpen == false` sau khi `HandleMessageAsync` hoàn tất [SH-CONSUMER-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: `HandleMessageAsync` chạy mất 2s; giữa chừng kênh bị đóng (`channel.IsOpen == false`). 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | `HandleMessageAsync` chạy mất 2s; giữa chừng kênh bị đóng (`channel.IsOpen == false`) |
| 8 | **Kết quả mong đợi** | Điều kiện `if (channel.IsOpen)` ở dòng 135 chặn lời gọi `BasicAckAsync` trên kênh đã đóng, tránh ném `AlreadyClosedException`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. SH-CONSUMER-0081 — Thoát sớm không gọi `BasicPublishAsync` hay `BasicNackAsync` trong khối `catch` nếu `channel.IsOpen == false` [SH-CONSUMER-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0081 |
| 3 | **Tên kiểm thử** | Thoát sớm không gọi `BasicPublishAsync` hay `BasicNackAsync` trong khối `catch` nếu `channel.IsOpen == false` [SH-CONSUMER-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: `HandleMessageAsync` ném lỗi đồng thời kênh AMQP vừa đứt (`!channel.IsOpen`). 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | `HandleMessageAsync` ném lỗi đồng thời kênh AMQP vừa đứt (`!channel.IsOpen`) |
| 8 | **Kết quả mong đợi** | Dòng 147 `if (!channel.IsOpen) return;` thoát an toàn; RabbitMQ tự động requeue bản tin chưa ACK khi kết nối đóng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. SH-CONSUMER-0082 — Thứ tự an toàn trong nhánh retry: `BasicPublishAsync` bản tin mới hoàn tất TRƯỚC KHI `BasicAckAsync` bản tin cũ [SH-CONSUMER-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0082 |
| 3 | **Tên kiểm thử** | Thứ tự an toàn trong nhánh retry: `BasicPublishAsync` bản tin mới hoàn tất TRƯỚC KHI `BasicAckAsync` bản tin cũ [SH-CONSUMER-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Inject failure right inside retry `BasicPublishAsync` (broker drops during retry publish). 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Inject failure right inside retry `BasicPublishAsync` (broker drops during retry publish) |
| 8 | **Kết quả mong đợi** | Vì `BasicPublishAsync` lỗi trước dòng 180, `BasicAckAsync` KHÔNG được gọi trên bản tin gốc -> broker thu hồi lại bản tin gốc, không mất message! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế chống mất tin nhắn chuẩn xác ở dòng 172-180 `RabbitMqTopicConsumerBase.cs`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. SH-CONSUMER-0083 — Ghi log Error đầy đủ `ConsumerName`, `RoutingKey` và số thứ tự `Attempt` (`retryCount + 1`: `1, 2, 3, 4`) mỗi khi lỗi [SH-CONSUMER-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0083 |
| 3 | **Tên kiểm thử** | Ghi log Error đầy đủ `ConsumerName`, `RoutingKey` và số thứ tự `Attempt` (`retryCount + 1`: `1, 2, 3, 4`) mỗi khi lỗi [SH-CONSUMER-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Message thất bại đủ 4 lần cho tới khi sang DLQ với `ILogger` spy. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Message thất bại đủ 4 lần cho tới khi sang DLQ với `ILogger` spy |
| 8 | **Kết quả mong đợi** | Ghi đúng 4 bản ghi `LogLevel.Error` chứa `Attempt = 1`, `Attempt = 2`, `Attempt = 3`, `Attempt = 4` kèm đối tượng `Exception`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. SH-CONSUMER-0084 — Xử lý bản tin trùng lặp (Duplicate Delivery cùng `MessageId`): handler idempotent bỏ qua hiệu ứng phụ và vẫn `BasicAckAsync` [SH-CONSUMER-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0084 |
| 3 | **Tên kiểm thử** | Xử lý bản tin trùng lặp (Duplicate Delivery cùng `MessageId`): handler idempotent bỏ qua hiệu ứng phụ và vẫn `BasicAckAsync` [SH-CONSUMER-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Gửi 2 message liên tiếp có cùng `MessageId = 'dup-001'` tới consumer gắn bộ lọc `ProcessedEvents`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Gửi 2 message liên tiếp có cùng `MessageId = 'dup-001'` tới consumer gắn bộ lọc `ProcessedEvents` |
| 8 | **Kết quả mong đợi** | Message 1 ghi trạng thái nghiệp vụ + `ProcessedEvents` và ACK; Message 2 thấy đã xử lý nên bỏ qua nghiệp vụ và vẫn ACK sạch không đẩy sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. SH-CONSUMER-0085 — Xử lý an toàn routing key lạ chưa hỗ trợ trong `HandleMessageAsync` (bỏ qua có ghi log và ACK thay vì lặp retry vô ích) [SH-CONSUMER-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0085 |
| 3 | **Tên kiểm thử** | Xử lý an toàn routing key lạ chưa hỗ trợ trong `HandleMessageAsync` (bỏ qua có ghi log và ACK thay vì lặp retry vô ích) [SH-CONSUMER-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Queue bind `recipe.*` nhận sự kiện tương lai `recipe.archived` chưa có case xử lý. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Queue bind `recipe.*` nhận sự kiện tương lai `recipe.archived` chưa có case xử lý |
| 8 | **Kết quả mong đợi** | Consumer không ném ngoại lệ không cần thiết, ghi log bỏ qua sự kiện lạ và ACK giải phóng hàng đợi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. SH-CONSUMER-0086 — Hủy `stoppingToken` đúng lúc đang chờ backoff retry `Task.Delay(500ms, cancellationToken)` [SH-CONSUMER-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0086 |
| 3 | **Tên kiểm thử** | Hủy `stoppingToken` đúng lúc đang chờ backoff retry `Task.Delay(500ms, cancellationToken)` [SH-CONSUMER-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Attempt 2 vừa lỗi, đang ở dòng 154 `await Task.Delay(500ms, cancellationToken)` thì host shutdown. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 2 vừa lỗi, đang ở dòng 154 `await Task.Delay(500ms, cancellationToken)` thì host shutdown |
| 8 | **Kết quả mong đợi** | Tác vụ chờ hủy ngay, KHÔNG gọi `BasicAckAsync` trên bản tin đang dang dở để broker giữ lại bản tin cho lần khởi động kế tiếp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. SH-CONSUMER-0087 — Truyền đúng `stoppingToken` vào `HandleMessageAsync(..., cancellationToken)` để hủy sớm truy vấn EF Core / HTTP [SH-CONSUMER-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0087 |
| 3 | **Tên kiểm thử** | Truyền đúng `stoppingToken` vào `HandleMessageAsync(..., cancellationToken)` để hủy sớm truy vấn EF Core / HTTP [SH-CONSUMER-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Inspect `CancellationToken` passed into `HandleMessageAsync`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Inspect `CancellationToken` passed into `HandleMessageAsync` |
| 8 | **Kết quả mong đợi** | Token bên trong `HandleMessageAsync` liên kết trực tiếp với `stoppingToken` của `BackgroundService`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. SH-CONSUMER-0088 — Metadata `x-death` do RabbitMQ tự động gắn khi message bị `BasicNack(requeue: false)` sang `DeadLetterQueue` [SH-CONSUMER-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0088 |
| 3 | **Tên kiểm thử** | Metadata `x-death` do RabbitMQ tự động gắn khi message bị `BasicNack(requeue: false)` sang `DeadLetterQueue` [SH-CONSUMER-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Đọc message thực tế từ `notification.events.dlq` sau khi bị NACK trên RabbitMQ container. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Đọc message thực tế từ `notification.events.dlq` sau khi bị NACK trên RabbitMQ container |
| 8 | **Kết quả mong đợi** | Header `x-death` trên message trong DLQ ghi nhận rõ `queue = notification.events`, `reason = rejected`, `exchange = jamesthew.events`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. SH-CONSUMER-0089 — Quy trình Replay vận hành từ DLQ về Queue chính sau khi khắc phục lỗi hạ tầng [SH-CONSUMER-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0089 |
| 3 | **Tên kiểm thử** | Quy trình Replay vận hành từ DLQ về Queue chính sau khi khắc phục lỗi hạ tầng [SH-CONSUMER-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Lấy bản tin từ `backend.subscription-sync.dlq`, xóa/reset `x-retry-count = 0` và phát lại vào `backend.subscription-sync`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Lấy bản tin từ `backend.subscription-sync.dlq`, xóa/reset `x-retry-count = 0` và phát lại vào `backend.subscription-sync` |
| 8 | **Kết quả mong đợi** | Consumer tiêu thụ bản tin replay với quota 3 lần retry mới, xử lý thành công và ACK sạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. SH-CONSUMER-0090 — Tuần tự hóa xử lý khi `PrefetchCount = 1`: message thứ 2 chỉ vào `HandleMessageAsync` SAU KHI message thứ 1 đã ACK [SH-CONSUMER-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0090 |
| 3 | **Tên kiểm thử** | Tuần tự hóa xử lý khi `PrefetchCount = 1`: message thứ 2 chỉ vào `HandleMessageAsync` SAU KHI message thứ 1 đã ACK [SH-CONSUMER-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Đưa 3 message vào queue; `HandleMessageAsync` giữ cổng đồng bộ 100ms mỗi message. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Đưa 3 message vào queue; `HandleMessageAsync` giữ cổng đồng bộ 100ms mỗi message |
| 8 | **Kết quả mong đợi** | Thời điểm bắt đầu xử lý msg #2 >= thời điểm ACK msg #1; mức độ song song tối đa trên 1 consumer instance bằng đúng `1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 91. SH-CONSUMER-0091 — Chia tải song song (Competing Consumers) khi chạy 2 instance của cùng `ConsumerName` trên cùng `QueueName` [SH-CONSUMER-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0091 |
| 3 | **Tên kiểm thử** | Chia tải song song (Competing Consumers) khi chạy 2 instance của cùng `ConsumerName` trên cùng `QueueName` [SH-CONSUMER-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: 2 consumer workers cùng nối vào `notification.events` với 20 messages chờ sẵn. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | 2 consumer workers cùng nối vào `notification.events` với 20 messages chờ sẵn |
| 8 | **Kết quả mong đợi** | Cả 2 instance cùng nhận việc luân phiên nhờ `PrefetchCount = 1`; tổng số message xử lý = 20, không bản tin nào bị xử lý trùng bởi cả 2 instance. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 92. SH-CONSUMER-0092 — Chống nghẽn hàng đợi (Anti-Starvation) khi Message #1 gặp lỗi retry: republish về cuối hàng đợi cho phép Message #2 chạy trước [SH-CONSUMER-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0092 |
| 3 | **Tên kiểm thử** | Chống nghẽn hàng đợi (Anti-Starvation) khi Message #1 gặp lỗi retry: republish về cuối hàng đợi cho phép Message #2 chạy trước [SH-CONSUMER-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Queue có [Msg #1 (sẽ lỗi tạm thời), Msg #2 (hợp lệ)]. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Queue có [Msg #1 (sẽ lỗi tạm thời), Msg #2 (hợp lệ)] |
| 8 | **Kết quả mong đợi** | Msg #1 lỗi -> chờ 250ms -> republish về cuối queue và ACK gốc -> Msg #2 ở đầu queue được xử lý thành công ngay trước khi bản retry của Msg #1 đến lượt! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 93. SH-CONSUMER-0093 — Kiểm thử ngoại lệ `OutOfMemoryException` / `InvalidOperationException` từ DI scope bên trong `HandleMessageAsync` [SH-CONSUMER-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0093 |
| 3 | **Tên kiểm thử** | Kiểm thử ngoại lệ `OutOfMemoryException` / `InvalidOperationException` từ DI scope bên trong `HandleMessageAsync` [SH-CONSUMER-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: `HandleMessageAsync` ném `InvalidOperationException` khi resolve scoped service. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | `HandleMessageAsync` ném `InvalidOperationException` khi resolve scoped service |
| 8 | **Kết quả mong đợi** | Được khối `catch (Exception exception)` bắt gọn, áp dụng chính sách retry 3 lần rồi đưa sang DLQ mà không làm sập process. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 94. SH-CONSUMER-0094 — Tương thích header `x-retry-count` dạng `long` (`2L`) do công cụ RabbitMQ Management UI / Shovel phát vào [SH-CONSUMER-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0094 |
| 3 | **Tên kiểm thử** | Tương thích header `x-retry-count` dạng `long` (`2L`) do công cụ RabbitMQ Management UI / Shovel phát vào [SH-CONSUMER-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Publish message từ Management API với header `x-retry-count = 2` (AMQP 64-bit signed int) và gây lỗi handler. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Publish message từ Management API với header `x-retry-count = 2` (AMQP 64-bit signed int) và gây lỗi handler |
| 8 | **Kết quả mong đợi** | `DeliveryRetryPolicy.ReadRetryCount` đọc đúng `2`, consumer chờ `750ms` và nâng `x-retry-count` lên `3`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 95. SH-CONSUMER-0095 — Tương thích header `x-retry-count` dạng `byte[]` UTF-8 `"3"` từ script vận hành ngoài: từ chối retry ngay và đẩy DLQ [SH-CONSUMER-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0095 |
| 3 | **Tên kiểm thử** | Tương thích header `x-retry-count` dạng `byte[]` UTF-8 `"3"` từ script vận hành ngoài: từ chối retry ngay và đẩy DLQ [SH-CONSUMER-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Delivery có `Headers["x-retry-count"] = UTF8("3")` và handler ném lỗi. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Delivery có `Headers["x-retry-count"] = UTF8("3")` và handler ném lỗi |
| 8 | **Kết quả mong đợi** | `ReadRetryCount` trả `3` -> `CanRetry` trả `false` -> `BasicNackAsync(requeue: false)` sang DLQ ngay lập tức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 96. SH-CONSUMER-0096 — Xử lý payload rỗng `0 byte` gửi tới consumer sử dụng `IntegrationEventSerializer.Deserialize`: vào thẳng DLQ không retry [SH-CONSUMER-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0096 |
| 3 | **Tên kiểm thử** | Xử lý payload rỗng `0 byte` gửi tới consumer sử dụng `IntegrationEventSerializer.Deserialize`: vào thẳng DLQ không retry [SH-CONSUMER-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Publish empty body `byte[0]` tới `catalog.engagement-sync`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Publish empty body `byte[0]` tới `catalog.engagement-sync` |
| 8 | **Kết quả mong đợi** | `Deserialize` ném `JsonException` -> `CanRetry == false` -> 1 lần `BasicNack(requeue: false)` thẳng vào `catalog.engagement-sync.dlq`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 97. SH-CONSUMER-0097 — Kiểm thử chịu tải 500 sự kiện liên tiếp qua `RabbitMqTopicConsumerBase` không rò rỉ vùng nhớ `ReadOnlyMemory<byte>` [SH-CONSUMER-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0097 |
| 3 | **Tên kiểm thử** | Kiểm thử chịu tải 500 sự kiện liên tiếp qua `RabbitMqTopicConsumerBase` không rò rỉ vùng nhớ `ReadOnlyMemory<byte>` [SH-CONSUMER-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Phát liên tục 500 `ContestVoteCastedEvent` vào consumer. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Phát liên tục 500 `ContestVoteCastedEvent` vào consumer |
| 8 | **Kết quả mong đợi** | Toàn bộ 500 sự kiện được ACK đầy đủ, 0 message rơi rớt, bộ nhớ managed ổn định sau GC. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 98. SH-CONSUMER-0098 — Xác minh hành vi khi `BasicProperties` hoàn toàn `null` (giao thức thô tối giản): không ném `NullReferenceException` [SH-CONSUMER-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0098 |
| 3 | **Tên kiểm thử** | Xác minh hành vi khi `BasicProperties` hoàn toàn `null` (giao thức thô tối giản): không ném `NullReferenceException` [SH-CONSUMER-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Simulated `BasicDeliverEventArgs` with `BasicProperties = null`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Simulated `BasicDeliverEventArgs` with `BasicProperties = null` |
| 8 | **Kết quả mong đợi** | Toàn bộ toán tử null-conditional `delivery.BasicProperties?.MessageId`, `?.Headers`, `?.ContentType`, `?.Type` bảo vệ an toàn mọi nhánh thành công và lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 99. SH-CONSUMER-0099 — Đảm bảo `multiple: false` trên cả `BasicAckAsync` và `BasicNackAsync` để không vô tình xác nhận/hủy lây sang deliveryTag trước đó [SH-CONSUMER-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0099 |
| 3 | **Tên kiểm thử** | Đảm bảo `multiple: false` trên cả `BasicAckAsync` và `BasicNackAsync` để không vô tình xác nhận/hủy lây sang deliveryTag trước đó [SH-CONSUMER-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Kiểm tra tham số `multiple` tại dòng 137, 180 và 187 `RabbitMqTopicConsumerBase.cs` với `PrefetchCount = 5`. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Kiểm tra tham số `multiple` tại dòng 137, 180 và 187 `RabbitMqTopicConsumerBase.cs` với `PrefetchCount = 5` |
| 8 | **Kết quả mong đợi** | Mọi lệnh ACK/NACK đều truyền `multiple: false`, chỉ tác động đúng `delivery.DeliveryTag` của bản tin hiện hành. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 100. SH-CONSUMER-0100 — Tích hợp khép kín Publisher -> Topic Exchange -> Consumer -> Retry -> DLQ cho luồng lỗi và luồng thành công [SH-CONSUMER-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | SH-CONSUMER-0100 |
| 3 | **Tên kiểm thử** | Tích hợp khép kín Publisher -> Topic Exchange -> Consumer -> Retry -> DLQ cho luồng lỗi và luồng thành công [SH-CONSUMER-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng cơ chế xử lý từng bản tin `ProcessDeliveryAsync`, chính sách retry cô lập hàng đợi, độ trễ backoff và chuyển tiếp Dead-Letter Queue. |
| 5 | **Môi trường kiểm thử** | Môi trường QA Integration Harness trên .NET 10 cho `JamesThew.Shared.Messaging` + `JamesThew.Shared.Contracts`; RabbitMQ 3.13 container cô lập (Testcontainers / Docker QA port 5672, management 15672) kết hợp channel spy/fault-injector và SQL Outbox repository giả lập có kiểm soát giao dịch (`FetchPendingAsync`, `MarkPublishedAsync`, `MarkFailedAsync`); không dùng broker hoặc thông tin xác thực production. |
| 6 | **Các bước thực hiện** | 1) Khởi chạy consumer gắn handler kiểm thử theo kịch bản: Chạy đồng thời `RabbitMqOutboxPublisherBase` và `RabbitMqTopicConsumerBase` trên cùng broker với 1 sự kiện hợp lệ + 1 sự kiện lỗi DB vĩnh viễn. 2) Phát message kiểm thử và ghi nhận chuỗi lệnh `BasicAck`, `BasicPublish` (retry), `BasicNack` cùng độ trễ. 3) Kiểm tra trạng thái cuối cùng tại hàng đợi chính, hàng đợi `.dlq` và nhật ký lỗi. |
| 7 | **Dữ liệu để kiểm thử** | Chạy đồng thời `RabbitMqOutboxPublisherBase` và `RabbitMqTopicConsumerBase` trên cùng broker với 1 sự kiện hợp lệ + 1 sự kiện lỗi DB vĩnh viễn |
| 8 | **Kết quả mong đợi** | Sự kiện hợp lệ được Outbox đánh dấu `Published` và Consumer `ACK`; sự kiện lỗi DB cũng được Outbox đánh dấu `Published` (đã giao broker), Consumer thử đúng 4 lần (1 gốc + 3 retry) rồi cất an toàn vào `.dlq`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: shared/JamesThew.Shared.Messaging/RabbitMqTopicConsumerBase.cs; shared/JamesThew.Shared.Messaging/RabbitMqOutboxPublisherBase.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |
