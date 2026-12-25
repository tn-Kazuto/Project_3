# BILL-OUTBOX — Billing outbox/event

- **Service / Thư mục:** `02-billing` — Billing - Subscription
- **Mã nguồn đối chiếu:** `services/billing/`
- **Tổng số test case:** **80** (`Critical`: 0 · `Major`: 80 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `BILL-OUTBOX-0001` | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=publisher confirm ACK [BILL-OUTBOX-0001] | Major | Untested |
| 2 | `BILL-OUTBOX-0002` | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=publisher NACK [BILL-OUTBOX-0002] | Major | Untested |
| 3 | `BILL-OUTBOX-0003` | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=connection unavailable [BILL-OUTBOX-0003] | Major | Untested |
| 4 | `BILL-OUTBOX-0004` | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=publish timeout [BILL-OUTBOX-0004] | Major | Untested |
| 5 | `BILL-OUTBOX-0005` | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=broker reconnect succeeds [BILL-OUTBOX-0005] | Major | Untested |
| 6 | `BILL-OUTBOX-0006` | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=unroutable message [BILL-OUTBOX-0006] | Major | Untested |
| 7 | `BILL-OUTBOX-0007` | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=payload serialization failure [BILL-OUTBOX-0007] | Major | Untested |
| 8 | `BILL-OUTBOX-0008` | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0008] | Major | Untested |
| 9 | `BILL-OUTBOX-0009` | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=publisher confirm ACK [BILL-OUTBOX-0009] | Major | Untested |
| 10 | `BILL-OUTBOX-0010` | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=publisher NACK [BILL-OUTBOX-0010] | Major | Untested |
| 11 | `BILL-OUTBOX-0011` | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=connection unavailable [BILL-OUTBOX-0011] | Major | Untested |
| 12 | `BILL-OUTBOX-0012` | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=publish timeout [BILL-OUTBOX-0012] | Major | Untested |
| 13 | `BILL-OUTBOX-0013` | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=broker reconnect succeeds [BILL-OUTBOX-0013] | Major | Untested |
| 14 | `BILL-OUTBOX-0014` | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=unroutable message [BILL-OUTBOX-0014] | Major | Untested |
| 15 | `BILL-OUTBOX-0015` | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=payload serialization failure [BILL-OUTBOX-0015] | Major | Untested |
| 16 | `BILL-OUTBOX-0016` | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0016] | Major | Untested |
| 17 | `BILL-OUTBOX-0017` | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=publisher confirm ACK [BILL-OUTBOX-0017] | Major | Untested |
| 18 | `BILL-OUTBOX-0018` | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=publisher NACK [BILL-OUTBOX-0018] | Major | Untested |
| 19 | `BILL-OUTBOX-0019` | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=connection unavailable [BILL-OUTBOX-0019] | Major | Untested |
| 20 | `BILL-OUTBOX-0020` | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=publish timeout [BILL-OUTBOX-0020] | Major | Untested |
| 21 | `BILL-OUTBOX-0021` | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=broker reconnect succeeds [BILL-OUTBOX-0021] | Major | Untested |
| 22 | `BILL-OUTBOX-0022` | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=unroutable message [BILL-OUTBOX-0022] | Major | Untested |
| 23 | `BILL-OUTBOX-0023` | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=payload serialization failure [BILL-OUTBOX-0023] | Major | Untested |
| 24 | `BILL-OUTBOX-0024` | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0024] | Major | Untested |
| 25 | `BILL-OUTBOX-0025` | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=publisher confirm ACK [BILL-OUTBOX-0025] | Major | Untested |
| 26 | `BILL-OUTBOX-0026` | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=publisher NACK [BILL-OUTBOX-0026] | Major | Untested |
| 27 | `BILL-OUTBOX-0027` | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=connection unavailable [BILL-OUTBOX-0027] | Major | Untested |
| 28 | `BILL-OUTBOX-0028` | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=publish timeout [BILL-OUTBOX-0028] | Major | Untested |
| 29 | `BILL-OUTBOX-0029` | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=broker reconnect succeeds [BILL-OUTBOX-0029] | Major | Untested |
| 30 | `BILL-OUTBOX-0030` | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=unroutable message [BILL-OUTBOX-0030] | Major | Untested |
| 31 | `BILL-OUTBOX-0031` | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=payload serialization failure [BILL-OUTBOX-0031] | Major | Untested |
| 32 | `BILL-OUTBOX-0032` | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0032] | Major | Untested |
| 33 | `BILL-OUTBOX-0033` | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=publisher confirm ACK [BILL-OUTBOX-0033] | Major | Untested |
| 34 | `BILL-OUTBOX-0034` | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=publisher NACK [BILL-OUTBOX-0034] | Major | Untested |
| 35 | `BILL-OUTBOX-0035` | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=connection unavailable [BILL-OUTBOX-0035] | Major | Untested |
| 36 | `BILL-OUTBOX-0036` | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=publish timeout [BILL-OUTBOX-0036] | Major | Untested |
| 37 | `BILL-OUTBOX-0037` | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=broker reconnect succeeds [BILL-OUTBOX-0037] | Major | Untested |
| 38 | `BILL-OUTBOX-0038` | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=unroutable message [BILL-OUTBOX-0038] | Major | Untested |
| 39 | `BILL-OUTBOX-0039` | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=payload serialization failure [BILL-OUTBOX-0039] | Major | Untested |
| 40 | `BILL-OUTBOX-0040` | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0040] | Major | Untested |
| 41 | `BILL-OUTBOX-0041` | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=publisher confirm ACK [BILL-OUTBOX-0041] | Major | Untested |
| 42 | `BILL-OUTBOX-0042` | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=publisher NACK [BILL-OUTBOX-0042] | Major | Untested |
| 43 | `BILL-OUTBOX-0043` | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=connection unavailable [BILL-OUTBOX-0043] | Major | Untested |
| 44 | `BILL-OUTBOX-0044` | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=publish timeout [BILL-OUTBOX-0044] | Major | Untested |
| 45 | `BILL-OUTBOX-0045` | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=broker reconnect succeeds [BILL-OUTBOX-0045] | Major | Untested |
| 46 | `BILL-OUTBOX-0046` | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=unroutable message [BILL-OUTBOX-0046] | Major | Untested |
| 47 | `BILL-OUTBOX-0047` | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=payload serialization failure [BILL-OUTBOX-0047] | Major | Untested |
| 48 | `BILL-OUTBOX-0048` | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0048] | Major | Untested |
| 49 | `BILL-OUTBOX-0049` | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=publisher confirm ACK [BILL-OUTBOX-0049] | Major | Untested |
| 50 | `BILL-OUTBOX-0050` | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=publisher NACK [BILL-OUTBOX-0050] | Major | Untested |
| 51 | `BILL-OUTBOX-0051` | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=connection unavailable [BILL-OUTBOX-0051] | Major | Untested |
| 52 | `BILL-OUTBOX-0052` | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=publish timeout [BILL-OUTBOX-0052] | Major | Untested |
| 53 | `BILL-OUTBOX-0053` | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=broker reconnect succeeds [BILL-OUTBOX-0053] | Major | Untested |
| 54 | `BILL-OUTBOX-0054` | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=unroutable message [BILL-OUTBOX-0054] | Major | Untested |
| 55 | `BILL-OUTBOX-0055` | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=payload serialization failure [BILL-OUTBOX-0055] | Major | Untested |
| 56 | `BILL-OUTBOX-0056` | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0056] | Major | Untested |
| 57 | `BILL-OUTBOX-0057` | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=publisher confirm ACK [BILL-OUTBOX-0057] | Major | Untested |
| 58 | `BILL-OUTBOX-0058` | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=publisher NACK [BILL-OUTBOX-0058] | Major | Untested |
| 59 | `BILL-OUTBOX-0059` | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=connection unavailable [BILL-OUTBOX-0059] | Major | Untested |
| 60 | `BILL-OUTBOX-0060` | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=publish timeout [BILL-OUTBOX-0060] | Major | Untested |
| 61 | `BILL-OUTBOX-0061` | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=broker reconnect succeeds [BILL-OUTBOX-0061] | Major | Untested |
| 62 | `BILL-OUTBOX-0062` | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=unroutable message [BILL-OUTBOX-0062] | Major | Untested |
| 63 | `BILL-OUTBOX-0063` | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=payload serialization failure [BILL-OUTBOX-0063] | Major | Untested |
| 64 | `BILL-OUTBOX-0064` | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0064] | Major | Untested |
| 65 | `BILL-OUTBOX-0065` | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=publisher confirm ACK [BILL-OUTBOX-0065] | Major | Untested |
| 66 | `BILL-OUTBOX-0066` | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=publisher NACK [BILL-OUTBOX-0066] | Major | Untested |
| 67 | `BILL-OUTBOX-0067` | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=connection unavailable [BILL-OUTBOX-0067] | Major | Untested |
| 68 | `BILL-OUTBOX-0068` | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=publish timeout [BILL-OUTBOX-0068] | Major | Untested |
| 69 | `BILL-OUTBOX-0069` | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=broker reconnect succeeds [BILL-OUTBOX-0069] | Major | Untested |
| 70 | `BILL-OUTBOX-0070` | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=unroutable message [BILL-OUTBOX-0070] | Major | Untested |
| 71 | `BILL-OUTBOX-0071` | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=payload serialization failure [BILL-OUTBOX-0071] | Major | Untested |
| 72 | `BILL-OUTBOX-0072` | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0072] | Major | Untested |
| 73 | `BILL-OUTBOX-0073` | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=publisher confirm ACK [BILL-OUTBOX-0073] | Major | Untested |
| 74 | `BILL-OUTBOX-0074` | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=publisher NACK [BILL-OUTBOX-0074] | Major | Untested |
| 75 | `BILL-OUTBOX-0075` | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=connection unavailable [BILL-OUTBOX-0075] | Major | Untested |
| 76 | `BILL-OUTBOX-0076` | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=publish timeout [BILL-OUTBOX-0076] | Major | Untested |
| 77 | `BILL-OUTBOX-0077` | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=broker reconnect succeeds [BILL-OUTBOX-0077] | Major | Untested |
| 78 | `BILL-OUTBOX-0078` | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=unroutable message [BILL-OUTBOX-0078] | Major | Untested |
| 79 | `BILL-OUTBOX-0079` | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=payload serialization failure [BILL-OUTBOX-0079] | Major | Untested |
| 80 | `BILL-OUTBOX-0080` | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0080] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. BILL-OUTBOX-0001 — Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=publisher confirm ACK [BILL-OUTBOX-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0001 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=publisher confirm ACK [BILL-OUTBOX-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=no pending rows; outcome=publisher confirm ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=no pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=publisher confirm ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=no pending rows; case input: batch=no pending rows; outcome=publisher confirm ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No publish call and no database mutation [Đối chiếu cho biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=publisher confirm ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. BILL-OUTBOX-0002 — Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=publisher NACK [BILL-OUTBOX-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0002 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=publisher NACK [BILL-OUTBOX-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=no pending rows; outcome=publisher NACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=no pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=publisher NACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=no pending rows; case input: batch=no pending rows; outcome=publisher NACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No publish call and no database mutation [Đối chiếu cho biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=publisher NACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. BILL-OUTBOX-0003 — Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=connection unavailable [BILL-OUTBOX-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0003 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=connection unavailable [BILL-OUTBOX-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=no pending rows; outcome=connection unavailable'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=no pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=connection unavailable]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=no pending rows; case input: batch=no pending rows; outcome=connection unavailable; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No publish call and no database mutation [Đối chiếu cho biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=connection unavailable] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. BILL-OUTBOX-0004 — Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=publish timeout [BILL-OUTBOX-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0004 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=publish timeout [BILL-OUTBOX-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=no pending rows; outcome=publish timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=no pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=publish timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=no pending rows; case input: batch=no pending rows; outcome=publish timeout; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No publish call and no database mutation [Đối chiếu cho biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=publish timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. BILL-OUTBOX-0005 — Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=broker reconnect succeeds [BILL-OUTBOX-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0005 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=broker reconnect succeeds [BILL-OUTBOX-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=no pending rows; outcome=broker reconnect succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=no pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=broker reconnect succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=no pending rows; case input: batch=no pending rows; outcome=broker reconnect succeeds; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No publish call and no database mutation [Đối chiếu cho biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=broker reconnect succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. BILL-OUTBOX-0006 — Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=unroutable message [BILL-OUTBOX-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0006 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=unroutable message [BILL-OUTBOX-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=no pending rows; outcome=unroutable message'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=no pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=unroutable message]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=no pending rows; case input: batch=no pending rows; outcome=unroutable message; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No publish call and no database mutation [Đối chiếu cho biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=unroutable message] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. BILL-OUTBOX-0007 — Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=payload serialization failure [BILL-OUTBOX-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0007 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=payload serialization failure [BILL-OUTBOX-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=no pending rows; outcome=payload serialization failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=no pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=payload serialization failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=no pending rows; case input: batch=no pending rows; outcome=payload serialization failure; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No publish call and no database mutation [Đối chiếu cho biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=payload serialization failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. BILL-OUTBOX-0008 — Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0008 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing [BillingOutboxMessages fixture=no pending rows] — batch=no pending rows; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=no pending rows; outcome=SQL update failure after broker ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=no pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=SQL update failure after broker ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=no pending rows; case input: batch=no pending rows; outcome=SQL update failure after broker ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No publish call and no database mutation [Đối chiếu cho biến thể: BillingOutboxMessages fixture=no pending rows — batch=no pending rows; outcome=SQL update failure after broker ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. BILL-OUTBOX-0009 — Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=publisher confirm ACK [BILL-OUTBOX-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0009 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=publisher confirm ACK [BILL-OUTBOX-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one activation event; outcome=publisher confirm ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one activation event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one activation event; outcome=publisher confirm ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one activation event; case input: batch=one activation event; outcome=publisher confirm ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set PublishedAtUtc, clear LastError, preserve payload/routing key and ordering [Đối chiếu cho biến thể: batch=one activation event; outcome=publisher confirm ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. BILL-OUTBOX-0010 — Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=publisher NACK [BILL-OUTBOX-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0010 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=publisher NACK [BILL-OUTBOX-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one activation event; outcome=publisher NACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one activation event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one activation event; outcome=publisher NACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one activation event; case input: batch=one activation event; outcome=publisher NACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one activation event; outcome=publisher NACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. BILL-OUTBOX-0011 — Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=connection unavailable [BILL-OUTBOX-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0011 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=connection unavailable [BILL-OUTBOX-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one activation event; outcome=connection unavailable'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one activation event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one activation event; outcome=connection unavailable]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one activation event; case input: batch=one activation event; outcome=connection unavailable; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one activation event; outcome=connection unavailable] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. BILL-OUTBOX-0012 — Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=publish timeout [BILL-OUTBOX-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0012 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=publish timeout [BILL-OUTBOX-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one activation event; outcome=publish timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one activation event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one activation event; outcome=publish timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one activation event; case input: batch=one activation event; outcome=publish timeout; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one activation event; outcome=publish timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. BILL-OUTBOX-0013 — Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=broker reconnect succeeds [BILL-OUTBOX-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0013 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=broker reconnect succeeds [BILL-OUTBOX-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one activation event; outcome=broker reconnect succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one activation event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one activation event; outcome=broker reconnect succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one activation event; case input: batch=one activation event; outcome=broker reconnect succeeds; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one activation event; outcome=broker reconnect succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. BILL-OUTBOX-0014 — Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=unroutable message [BILL-OUTBOX-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0014 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=unroutable message [BILL-OUTBOX-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one activation event; outcome=unroutable message'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one activation event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one activation event; outcome=unroutable message]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one activation event; case input: batch=one activation event; outcome=unroutable message; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one activation event; outcome=unroutable message] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. BILL-OUTBOX-0015 — Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=payload serialization failure [BILL-OUTBOX-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0015 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=payload serialization failure [BILL-OUTBOX-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one activation event; outcome=payload serialization failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one activation event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one activation event; outcome=payload serialization failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one activation event; case input: batch=one activation event; outcome=payload serialization failure; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one activation event; outcome=payload serialization failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. BILL-OUTBOX-0016 — Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0016 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one activation event; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one activation event; outcome=SQL update failure after broker ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one activation event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one activation event; outcome=SQL update failure after broker ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one activation event; case input: batch=one activation event; outcome=SQL update failure after broker ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Message may be published but remains pending; retry is at-least-once and consumer must deduplicate; no false PublishedAtUtc [Đối chiếu cho biến thể: batch=one activation event; outcome=SQL update failure after broker ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. BILL-OUTBOX-0017 — Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=publisher confirm ACK [BILL-OUTBOX-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0017 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=publisher confirm ACK [BILL-OUTBOX-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one expiration event; outcome=publisher confirm ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one expiration event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one expiration event; outcome=publisher confirm ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one expiration event; case input: batch=one expiration event; outcome=publisher confirm ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set PublishedAtUtc, clear LastError, preserve payload/routing key and ordering [Đối chiếu cho biến thể: batch=one expiration event; outcome=publisher confirm ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. BILL-OUTBOX-0018 — Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=publisher NACK [BILL-OUTBOX-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0018 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=publisher NACK [BILL-OUTBOX-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one expiration event; outcome=publisher NACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one expiration event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one expiration event; outcome=publisher NACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one expiration event; case input: batch=one expiration event; outcome=publisher NACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one expiration event; outcome=publisher NACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. BILL-OUTBOX-0019 — Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=connection unavailable [BILL-OUTBOX-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0019 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=connection unavailable [BILL-OUTBOX-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one expiration event; outcome=connection unavailable'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one expiration event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one expiration event; outcome=connection unavailable]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one expiration event; case input: batch=one expiration event; outcome=connection unavailable; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one expiration event; outcome=connection unavailable] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. BILL-OUTBOX-0020 — Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=publish timeout [BILL-OUTBOX-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0020 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=publish timeout [BILL-OUTBOX-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one expiration event; outcome=publish timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one expiration event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one expiration event; outcome=publish timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one expiration event; case input: batch=one expiration event; outcome=publish timeout; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one expiration event; outcome=publish timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. BILL-OUTBOX-0021 — Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=broker reconnect succeeds [BILL-OUTBOX-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0021 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=broker reconnect succeeds [BILL-OUTBOX-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one expiration event; outcome=broker reconnect succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one expiration event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one expiration event; outcome=broker reconnect succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one expiration event; case input: batch=one expiration event; outcome=broker reconnect succeeds; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one expiration event; outcome=broker reconnect succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. BILL-OUTBOX-0022 — Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=unroutable message [BILL-OUTBOX-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0022 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=unroutable message [BILL-OUTBOX-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one expiration event; outcome=unroutable message'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one expiration event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one expiration event; outcome=unroutable message]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one expiration event; case input: batch=one expiration event; outcome=unroutable message; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one expiration event; outcome=unroutable message] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. BILL-OUTBOX-0023 — Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=payload serialization failure [BILL-OUTBOX-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0023 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=payload serialization failure [BILL-OUTBOX-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one expiration event; outcome=payload serialization failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one expiration event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one expiration event; outcome=payload serialization failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one expiration event; case input: batch=one expiration event; outcome=payload serialization failure; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=one expiration event; outcome=payload serialization failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. BILL-OUTBOX-0024 — Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0024 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=one expiration event; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=one expiration event; outcome=SQL update failure after broker ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=one expiration event |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=one expiration event; outcome=SQL update failure after broker ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=one expiration event; case input: batch=one expiration event; outcome=SQL update failure after broker ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Message may be published but remains pending; retry is at-least-once and consumer must deduplicate; no false PublishedAtUtc [Đối chiếu cho biến thể: batch=one expiration event; outcome=SQL update failure after broker ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. BILL-OUTBOX-0025 — Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=publisher confirm ACK [BILL-OUTBOX-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0025 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=publisher confirm ACK [BILL-OUTBOX-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=exact configured batch limit; outcome=publisher confirm ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=exact configured batch limit |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=exact configured batch limit; outcome=publisher confirm ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=exact configured batch limit; case input: batch=exact configured batch limit; outcome=publisher confirm ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set PublishedAtUtc, clear LastError, preserve payload/routing key and ordering [Đối chiếu cho biến thể: batch=exact configured batch limit; outcome=publisher confirm ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. BILL-OUTBOX-0026 — Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=publisher NACK [BILL-OUTBOX-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0026 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=publisher NACK [BILL-OUTBOX-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=exact configured batch limit; outcome=publisher NACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=exact configured batch limit |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=exact configured batch limit; outcome=publisher NACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=exact configured batch limit; case input: batch=exact configured batch limit; outcome=publisher NACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=exact configured batch limit; outcome=publisher NACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. BILL-OUTBOX-0027 — Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=connection unavailable [BILL-OUTBOX-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0027 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=connection unavailable [BILL-OUTBOX-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=exact configured batch limit; outcome=connection unavailable'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=exact configured batch limit |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=exact configured batch limit; outcome=connection unavailable]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=exact configured batch limit; case input: batch=exact configured batch limit; outcome=connection unavailable; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=exact configured batch limit; outcome=connection unavailable] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. BILL-OUTBOX-0028 — Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=publish timeout [BILL-OUTBOX-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0028 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=publish timeout [BILL-OUTBOX-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=exact configured batch limit; outcome=publish timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=exact configured batch limit |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=exact configured batch limit; outcome=publish timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=exact configured batch limit; case input: batch=exact configured batch limit; outcome=publish timeout; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=exact configured batch limit; outcome=publish timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. BILL-OUTBOX-0029 — Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=broker reconnect succeeds [BILL-OUTBOX-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0029 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=broker reconnect succeeds [BILL-OUTBOX-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=exact configured batch limit; outcome=broker reconnect succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=exact configured batch limit |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=exact configured batch limit; outcome=broker reconnect succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=exact configured batch limit; case input: batch=exact configured batch limit; outcome=broker reconnect succeeds; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=exact configured batch limit; outcome=broker reconnect succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. BILL-OUTBOX-0030 — Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=unroutable message [BILL-OUTBOX-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0030 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=unroutable message [BILL-OUTBOX-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=exact configured batch limit; outcome=unroutable message'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=exact configured batch limit |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=exact configured batch limit; outcome=unroutable message]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=exact configured batch limit; case input: batch=exact configured batch limit; outcome=unroutable message; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=exact configured batch limit; outcome=unroutable message] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. BILL-OUTBOX-0031 — Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=payload serialization failure [BILL-OUTBOX-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0031 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=payload serialization failure [BILL-OUTBOX-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=exact configured batch limit; outcome=payload serialization failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=exact configured batch limit |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=exact configured batch limit; outcome=payload serialization failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=exact configured batch limit; case input: batch=exact configured batch limit; outcome=payload serialization failure; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=exact configured batch limit; outcome=payload serialization failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. BILL-OUTBOX-0032 — Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0032 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=exact configured batch limit; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=exact configured batch limit; outcome=SQL update failure after broker ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=exact configured batch limit |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=exact configured batch limit; outcome=SQL update failure after broker ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=exact configured batch limit; case input: batch=exact configured batch limit; outcome=SQL update failure after broker ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Message may be published but remains pending; retry is at-least-once and consumer must deduplicate; no false PublishedAtUtc [Đối chiếu cho biến thể: batch=exact configured batch limit; outcome=SQL update failure after broker ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. BILL-OUTBOX-0033 — Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=publisher confirm ACK [BILL-OUTBOX-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0033 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=publisher confirm ACK [BILL-OUTBOX-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=batch limit plus one; outcome=publisher confirm ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=batch limit plus one |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=batch limit plus one; outcome=publisher confirm ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=batch limit plus one; case input: batch=batch limit plus one; outcome=publisher confirm ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set PublishedAtUtc, clear LastError, preserve payload/routing key and ordering [Đối chiếu cho biến thể: batch=batch limit plus one; outcome=publisher confirm ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. BILL-OUTBOX-0034 — Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=publisher NACK [BILL-OUTBOX-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0034 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=publisher NACK [BILL-OUTBOX-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=batch limit plus one; outcome=publisher NACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=batch limit plus one |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=batch limit plus one; outcome=publisher NACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=batch limit plus one; case input: batch=batch limit plus one; outcome=publisher NACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=batch limit plus one; outcome=publisher NACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. BILL-OUTBOX-0035 — Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=connection unavailable [BILL-OUTBOX-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0035 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=connection unavailable [BILL-OUTBOX-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=batch limit plus one; outcome=connection unavailable'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=batch limit plus one |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=batch limit plus one; outcome=connection unavailable]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=batch limit plus one; case input: batch=batch limit plus one; outcome=connection unavailable; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=batch limit plus one; outcome=connection unavailable] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. BILL-OUTBOX-0036 — Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=publish timeout [BILL-OUTBOX-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0036 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=publish timeout [BILL-OUTBOX-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=batch limit plus one; outcome=publish timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=batch limit plus one |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=batch limit plus one; outcome=publish timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=batch limit plus one; case input: batch=batch limit plus one; outcome=publish timeout; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=batch limit plus one; outcome=publish timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. BILL-OUTBOX-0037 — Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=broker reconnect succeeds [BILL-OUTBOX-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0037 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=broker reconnect succeeds [BILL-OUTBOX-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=batch limit plus one; outcome=broker reconnect succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=batch limit plus one |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=batch limit plus one; outcome=broker reconnect succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=batch limit plus one; case input: batch=batch limit plus one; outcome=broker reconnect succeeds; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=batch limit plus one; outcome=broker reconnect succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. BILL-OUTBOX-0038 — Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=unroutable message [BILL-OUTBOX-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0038 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=unroutable message [BILL-OUTBOX-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=batch limit plus one; outcome=unroutable message'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=batch limit plus one |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=batch limit plus one; outcome=unroutable message]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=batch limit plus one; case input: batch=batch limit plus one; outcome=unroutable message; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=batch limit plus one; outcome=unroutable message] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. BILL-OUTBOX-0039 — Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=payload serialization failure [BILL-OUTBOX-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0039 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=payload serialization failure [BILL-OUTBOX-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=batch limit plus one; outcome=payload serialization failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=batch limit plus one |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=batch limit plus one; outcome=payload serialization failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=batch limit plus one; case input: batch=batch limit plus one; outcome=payload serialization failure; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=batch limit plus one; outcome=payload serialization failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. BILL-OUTBOX-0040 — Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0040 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=batch limit plus one; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=batch limit plus one; outcome=SQL update failure after broker ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=batch limit plus one |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=batch limit plus one; outcome=SQL update failure after broker ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=batch limit plus one; case input: batch=batch limit plus one; outcome=SQL update failure after broker ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Message may be published but remains pending; retry is at-least-once and consumer must deduplicate; no false PublishedAtUtc [Đối chiếu cho biến thể: batch=batch limit plus one; outcome=SQL update failure after broker ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. BILL-OUTBOX-0041 — Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=publisher confirm ACK [BILL-OUTBOX-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0041 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=publisher confirm ACK [BILL-OUTBOX-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=multiple messages ordered by CreatedAtUtc; outcome=publisher confirm ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=publisher confirm ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc; case input: batch=multiple messages ordered by CreatedAtUtc; outcome=publisher confirm ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set PublishedAtUtc, clear LastError, preserve payload/routing key and ordering [Đối chiếu cho biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=publisher confirm ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. BILL-OUTBOX-0042 — Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=publisher NACK [BILL-OUTBOX-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0042 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=publisher NACK [BILL-OUTBOX-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=multiple messages ordered by CreatedAtUtc; outcome=publisher NACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=publisher NACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc; case input: batch=multiple messages ordered by CreatedAtUtc; outcome=publisher NACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=publisher NACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. BILL-OUTBOX-0043 — Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=connection unavailable [BILL-OUTBOX-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0043 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=connection unavailable [BILL-OUTBOX-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=multiple messages ordered by CreatedAtUtc; outcome=connection unavailable'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=connection unavailable]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc; case input: batch=multiple messages ordered by CreatedAtUtc; outcome=connection unavailable; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=connection unavailable] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. BILL-OUTBOX-0044 — Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=publish timeout [BILL-OUTBOX-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0044 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=publish timeout [BILL-OUTBOX-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=multiple messages ordered by CreatedAtUtc; outcome=publish timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=publish timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc; case input: batch=multiple messages ordered by CreatedAtUtc; outcome=publish timeout; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=publish timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. BILL-OUTBOX-0045 — Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=broker reconnect succeeds [BILL-OUTBOX-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0045 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=broker reconnect succeeds [BILL-OUTBOX-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=multiple messages ordered by CreatedAtUtc; outcome=broker reconnect succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=broker reconnect succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc; case input: batch=multiple messages ordered by CreatedAtUtc; outcome=broker reconnect succeeds; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=broker reconnect succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. BILL-OUTBOX-0046 — Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=unroutable message [BILL-OUTBOX-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0046 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=unroutable message [BILL-OUTBOX-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=multiple messages ordered by CreatedAtUtc; outcome=unroutable message'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=unroutable message]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc; case input: batch=multiple messages ordered by CreatedAtUtc; outcome=unroutable message; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=unroutable message] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. BILL-OUTBOX-0047 — Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=payload serialization failure [BILL-OUTBOX-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0047 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=payload serialization failure [BILL-OUTBOX-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=multiple messages ordered by CreatedAtUtc; outcome=payload serialization failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=payload serialization failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc; case input: batch=multiple messages ordered by CreatedAtUtc; outcome=payload serialization failure; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=payload serialization failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. BILL-OUTBOX-0048 — Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0048 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=multiple messages ordered by CreatedAtUtc; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=multiple messages ordered by CreatedAtUtc; outcome=SQL update failure after broker ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=SQL update failure after broker ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=multiple messages ordered by CreatedAtUtc; case input: batch=multiple messages ordered by CreatedAtUtc; outcome=SQL update failure after broker ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Message may be published but remains pending; retry is at-least-once and consumer must deduplicate; no false PublishedAtUtc [Đối chiếu cho biến thể: batch=multiple messages ordered by CreatedAtUtc; outcome=SQL update failure after broker ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. BILL-OUTBOX-0049 — Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=publisher confirm ACK [BILL-OUTBOX-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0049 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=publisher confirm ACK [BILL-OUTBOX-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=already published plus pending rows; outcome=publisher confirm ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=already published plus pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=already published plus pending rows; outcome=publisher confirm ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=already published plus pending rows; case input: batch=already published plus pending rows; outcome=publisher confirm ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set PublishedAtUtc, clear LastError, preserve payload/routing key and ordering [Đối chiếu cho biến thể: batch=already published plus pending rows; outcome=publisher confirm ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. BILL-OUTBOX-0050 — Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=publisher NACK [BILL-OUTBOX-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0050 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=publisher NACK [BILL-OUTBOX-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=already published plus pending rows; outcome=publisher NACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=already published plus pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=already published plus pending rows; outcome=publisher NACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=already published plus pending rows; case input: batch=already published plus pending rows; outcome=publisher NACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=already published plus pending rows; outcome=publisher NACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. BILL-OUTBOX-0051 — Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=connection unavailable [BILL-OUTBOX-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0051 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=connection unavailable [BILL-OUTBOX-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=already published plus pending rows; outcome=connection unavailable'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=already published plus pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=already published plus pending rows; outcome=connection unavailable]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=already published plus pending rows; case input: batch=already published plus pending rows; outcome=connection unavailable; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=already published plus pending rows; outcome=connection unavailable] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. BILL-OUTBOX-0052 — Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=publish timeout [BILL-OUTBOX-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0052 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=publish timeout [BILL-OUTBOX-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=already published plus pending rows; outcome=publish timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=already published plus pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=already published plus pending rows; outcome=publish timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=already published plus pending rows; case input: batch=already published plus pending rows; outcome=publish timeout; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=already published plus pending rows; outcome=publish timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. BILL-OUTBOX-0053 — Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=broker reconnect succeeds [BILL-OUTBOX-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0053 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=broker reconnect succeeds [BILL-OUTBOX-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=already published plus pending rows; outcome=broker reconnect succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=already published plus pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=already published plus pending rows; outcome=broker reconnect succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=already published plus pending rows; case input: batch=already published plus pending rows; outcome=broker reconnect succeeds; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=already published plus pending rows; outcome=broker reconnect succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. BILL-OUTBOX-0054 — Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=unroutable message [BILL-OUTBOX-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0054 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=unroutable message [BILL-OUTBOX-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=already published plus pending rows; outcome=unroutable message'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=already published plus pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=already published plus pending rows; outcome=unroutable message]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=already published plus pending rows; case input: batch=already published plus pending rows; outcome=unroutable message; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=already published plus pending rows; outcome=unroutable message] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. BILL-OUTBOX-0055 — Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=payload serialization failure [BILL-OUTBOX-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0055 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=payload serialization failure [BILL-OUTBOX-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=already published plus pending rows; outcome=payload serialization failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=already published plus pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=already published plus pending rows; outcome=payload serialization failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=already published plus pending rows; case input: batch=already published plus pending rows; outcome=payload serialization failure; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=already published plus pending rows; outcome=payload serialization failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. BILL-OUTBOX-0056 — Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0056 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=already published plus pending rows; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=already published plus pending rows; outcome=SQL update failure after broker ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=already published plus pending rows |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=already published plus pending rows; outcome=SQL update failure after broker ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=already published plus pending rows; case input: batch=already published plus pending rows; outcome=SQL update failure after broker ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Message may be published but remains pending; retry is at-least-once and consumer must deduplicate; no false PublishedAtUtc [Đối chiếu cho biến thể: batch=already published plus pending rows; outcome=SQL update failure after broker ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. BILL-OUTBOX-0057 — Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=publisher confirm ACK [BILL-OUTBOX-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0057 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=publisher confirm ACK [BILL-OUTBOX-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=prior failed message with AttemptCount and LastError; outcome=publisher confirm ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=prior failed message with AttemptCount and LastError; outcome=publisher confirm ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError; case input: batch=prior failed message with AttemptCount and LastError; outcome=publisher confirm ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set PublishedAtUtc, clear LastError, preserve payload/routing key and ordering [Đối chiếu cho biến thể: batch=prior failed message with AttemptCount and LastError; outcome=publisher confirm ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. BILL-OUTBOX-0058 — Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=publisher NACK [BILL-OUTBOX-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0058 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=publisher NACK [BILL-OUTBOX-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=prior failed message with AttemptCount and LastError; outcome=publisher NACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=prior failed message with AttemptCount and LastError; outcome=publisher NACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError; case input: batch=prior failed message with AttemptCount and LastError; outcome=publisher NACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=prior failed message with AttemptCount and LastError; outcome=publisher NACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. BILL-OUTBOX-0059 — Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=connection unavailable [BILL-OUTBOX-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0059 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=connection unavailable [BILL-OUTBOX-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=prior failed message with AttemptCount and LastError; outcome=connection unavailable'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=prior failed message with AttemptCount and LastError; outcome=connection unavailable]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError; case input: batch=prior failed message with AttemptCount and LastError; outcome=connection unavailable; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=prior failed message with AttemptCount and LastError; outcome=connection unavailable] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. BILL-OUTBOX-0060 — Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=publish timeout [BILL-OUTBOX-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0060 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=publish timeout [BILL-OUTBOX-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=prior failed message with AttemptCount and LastError; outcome=publish timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=prior failed message with AttemptCount and LastError; outcome=publish timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError; case input: batch=prior failed message with AttemptCount and LastError; outcome=publish timeout; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=prior failed message with AttemptCount and LastError; outcome=publish timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. BILL-OUTBOX-0061 — Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=broker reconnect succeeds [BILL-OUTBOX-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0061 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=broker reconnect succeeds [BILL-OUTBOX-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=prior failed message with AttemptCount and LastError; outcome=broker reconnect succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=prior failed message with AttemptCount and LastError; outcome=broker reconnect succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError; case input: batch=prior failed message with AttemptCount and LastError; outcome=broker reconnect succeeds; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=prior failed message with AttemptCount and LastError; outcome=broker reconnect succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. BILL-OUTBOX-0062 — Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=unroutable message [BILL-OUTBOX-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0062 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=unroutable message [BILL-OUTBOX-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=prior failed message with AttemptCount and LastError; outcome=unroutable message'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=prior failed message with AttemptCount and LastError; outcome=unroutable message]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError; case input: batch=prior failed message with AttemptCount and LastError; outcome=unroutable message; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=prior failed message with AttemptCount and LastError; outcome=unroutable message] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. BILL-OUTBOX-0063 — Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=payload serialization failure [BILL-OUTBOX-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0063 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=payload serialization failure [BILL-OUTBOX-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=prior failed message with AttemptCount and LastError; outcome=payload serialization failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=prior failed message with AttemptCount and LastError; outcome=payload serialization failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError; case input: batch=prior failed message with AttemptCount and LastError; outcome=payload serialization failure; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=prior failed message with AttemptCount and LastError; outcome=payload serialization failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. BILL-OUTBOX-0064 — Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0064 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=prior failed message with AttemptCount and LastError; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=prior failed message with AttemptCount and LastError; outcome=SQL update failure after broker ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=prior failed message with AttemptCount and LastError; outcome=SQL update failure after broker ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=prior failed message with AttemptCount and LastError; case input: batch=prior failed message with AttemptCount and LastError; outcome=SQL update failure after broker ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Message may be published but remains pending; retry is at-least-once and consumer must deduplicate; no false PublishedAtUtc [Đối chiếu cho biến thể: batch=prior failed message with AttemptCount and LastError; outcome=SQL update failure after broker ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. BILL-OUTBOX-0065 — Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=publisher confirm ACK [BILL-OUTBOX-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0065 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=publisher confirm ACK [BILL-OUTBOX-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=oversized LastError fixture; outcome=publisher confirm ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=oversized LastError fixture |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=oversized LastError fixture; outcome=publisher confirm ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=oversized LastError fixture; case input: batch=oversized LastError fixture; outcome=publisher confirm ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set PublishedAtUtc, clear LastError, preserve payload/routing key and ordering [Đối chiếu cho biến thể: batch=oversized LastError fixture; outcome=publisher confirm ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. BILL-OUTBOX-0066 — Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=publisher NACK [BILL-OUTBOX-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0066 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=publisher NACK [BILL-OUTBOX-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=oversized LastError fixture; outcome=publisher NACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=oversized LastError fixture |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=oversized LastError fixture; outcome=publisher NACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=oversized LastError fixture; case input: batch=oversized LastError fixture; outcome=publisher NACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=oversized LastError fixture; outcome=publisher NACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. BILL-OUTBOX-0067 — Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=connection unavailable [BILL-OUTBOX-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0067 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=connection unavailable [BILL-OUTBOX-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=oversized LastError fixture; outcome=connection unavailable'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=oversized LastError fixture |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=oversized LastError fixture; outcome=connection unavailable]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=oversized LastError fixture; case input: batch=oversized LastError fixture; outcome=connection unavailable; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=oversized LastError fixture; outcome=connection unavailable] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. BILL-OUTBOX-0068 — Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=publish timeout [BILL-OUTBOX-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0068 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=publish timeout [BILL-OUTBOX-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=oversized LastError fixture; outcome=publish timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=oversized LastError fixture |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=oversized LastError fixture; outcome=publish timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=oversized LastError fixture; case input: batch=oversized LastError fixture; outcome=publish timeout; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=oversized LastError fixture; outcome=publish timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. BILL-OUTBOX-0069 — Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=broker reconnect succeeds [BILL-OUTBOX-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0069 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=broker reconnect succeeds [BILL-OUTBOX-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=oversized LastError fixture; outcome=broker reconnect succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=oversized LastError fixture |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=oversized LastError fixture; outcome=broker reconnect succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=oversized LastError fixture; case input: batch=oversized LastError fixture; outcome=broker reconnect succeeds; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=oversized LastError fixture; outcome=broker reconnect succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. BILL-OUTBOX-0070 — Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=unroutable message [BILL-OUTBOX-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0070 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=unroutable message [BILL-OUTBOX-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=oversized LastError fixture; outcome=unroutable message'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=oversized LastError fixture |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=oversized LastError fixture; outcome=unroutable message]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=oversized LastError fixture; case input: batch=oversized LastError fixture; outcome=unroutable message; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=oversized LastError fixture; outcome=unroutable message] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. BILL-OUTBOX-0071 — Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=payload serialization failure [BILL-OUTBOX-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0071 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=payload serialization failure [BILL-OUTBOX-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=oversized LastError fixture; outcome=payload serialization failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=oversized LastError fixture |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=oversized LastError fixture; outcome=payload serialization failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=oversized LastError fixture; case input: batch=oversized LastError fixture; outcome=payload serialization failure; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=oversized LastError fixture; outcome=payload serialization failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. BILL-OUTBOX-0072 — Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0072 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=oversized LastError fixture; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=oversized LastError fixture; outcome=SQL update failure after broker ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=oversized LastError fixture |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=oversized LastError fixture; outcome=SQL update failure after broker ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=oversized LastError fixture; case input: batch=oversized LastError fixture; outcome=SQL update failure after broker ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Message may be published but remains pending; retry is at-least-once and consumer must deduplicate; no false PublishedAtUtc [Đối chiếu cho biến thể: batch=oversized LastError fixture; outcome=SQL update failure after broker ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. BILL-OUTBOX-0073 — Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=publisher confirm ACK [BILL-OUTBOX-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0073 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=publisher confirm ACK [BILL-OUTBOX-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=invalid/unknown routing key; outcome=publisher confirm ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=invalid/unknown routing key |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=invalid/unknown routing key; outcome=publisher confirm ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=invalid/unknown routing key; case input: batch=invalid/unknown routing key; outcome=publisher confirm ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set PublishedAtUtc, clear LastError, preserve payload/routing key and ordering [Đối chiếu cho biến thể: batch=invalid/unknown routing key; outcome=publisher confirm ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. BILL-OUTBOX-0074 — Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=publisher NACK [BILL-OUTBOX-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0074 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=publisher NACK [BILL-OUTBOX-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=invalid/unknown routing key; outcome=publisher NACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=invalid/unknown routing key |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=invalid/unknown routing key; outcome=publisher NACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=invalid/unknown routing key; case input: batch=invalid/unknown routing key; outcome=publisher NACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=invalid/unknown routing key; outcome=publisher NACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. BILL-OUTBOX-0075 — Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=connection unavailable [BILL-OUTBOX-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0075 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=connection unavailable [BILL-OUTBOX-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=invalid/unknown routing key; outcome=connection unavailable'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=invalid/unknown routing key |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=invalid/unknown routing key; outcome=connection unavailable]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=invalid/unknown routing key; case input: batch=invalid/unknown routing key; outcome=connection unavailable; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=invalid/unknown routing key; outcome=connection unavailable] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. BILL-OUTBOX-0076 — Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=publish timeout [BILL-OUTBOX-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0076 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=publish timeout [BILL-OUTBOX-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=invalid/unknown routing key; outcome=publish timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=invalid/unknown routing key |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=invalid/unknown routing key; outcome=publish timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=invalid/unknown routing key; case input: batch=invalid/unknown routing key; outcome=publish timeout; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=invalid/unknown routing key; outcome=publish timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. BILL-OUTBOX-0077 — Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=broker reconnect succeeds [BILL-OUTBOX-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0077 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=broker reconnect succeeds [BILL-OUTBOX-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=invalid/unknown routing key; outcome=broker reconnect succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=invalid/unknown routing key |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=invalid/unknown routing key; outcome=broker reconnect succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=invalid/unknown routing key; case input: batch=invalid/unknown routing key; outcome=broker reconnect succeeds; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=invalid/unknown routing key; outcome=broker reconnect succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. BILL-OUTBOX-0078 — Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=unroutable message [BILL-OUTBOX-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0078 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=unroutable message [BILL-OUTBOX-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=invalid/unknown routing key; outcome=unroutable message'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=invalid/unknown routing key |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=invalid/unknown routing key; outcome=unroutable message]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=invalid/unknown routing key; case input: batch=invalid/unknown routing key; outcome=unroutable message; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=invalid/unknown routing key; outcome=unroutable message] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. BILL-OUTBOX-0079 — Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=payload serialization failure [BILL-OUTBOX-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0079 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=payload serialization failure [BILL-OUTBOX-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=invalid/unknown routing key; outcome=payload serialization failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=invalid/unknown routing key |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=invalid/unknown routing key; outcome=payload serialization failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=invalid/unknown routing key; case input: batch=invalid/unknown routing key; outcome=payload serialization failure; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Keep PublishedAtUtc null; increment AttemptCount; store bounded/sanitized LastError; retry on a later poll without losing message [Đối chiếu cho biến thể: batch=invalid/unknown routing key; outcome=payload serialization failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. BILL-OUTBOX-0080 — Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | BILL-OUTBOX-0080 |
| 3 | **Tên kiểm thử** | Phát sự kiện Transactional Outbox trên Billing — batch=invalid/unknown routing key; outcome=SQL update failure after broker ACK [BILL-OUTBOX-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Transactional outbox publishing' khi 'Pending batch shape × broker/storage outcome' bằng dữ liệu 'batch=invalid/unknown routing key; outcome=SQL update failure after broker ACK'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: BillingOutboxMessages fixture=invalid/unknown routing key |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: batch=invalid/unknown routing key; outcome=SQL update failure after broker ACK]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: BillingOutboxMessages fixture=invalid/unknown routing key; case input: batch=invalid/unknown routing key; outcome=SQL update failure after broker ACK; request data/action: Run one publisher iteration against isolated RabbitMQ test broker/stub; inspect publish count and persisted retry fields |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu publish count, message ID, confirm, retry count, next attempt và published marker. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Message may be published but remains pending; retry is at-least-once and consumer must deduplicate; no false PublishedAtUtc [Đối chiếu cho biến thể: batch=invalid/unknown routing key; outcome=SQL update failure after broker ACK] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: BillingOutboxPublisher.FetchPendingAsync/MarkPublishedAsync/MarkFailedAsync; RabbitMqOutboxPublisherBase. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
