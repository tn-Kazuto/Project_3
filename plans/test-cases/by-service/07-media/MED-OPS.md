# MED-OPS — Health/persistence/outbox Media

- **Service / Thư mục:** `07-media` — Media Upload
- **Mã nguồn đối chiếu:** `services/media/`
- **Tổng số test case:** **60** (`Critical`: 0 · `Major`: 60 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `MED-OPS-0001` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL available / clean startup [MED-OPS-0001] | Major | Untested |
| 2 | `MED-OPS-0002` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL available / restart after failure [MED-OPS-0002] | Major | Untested |
| 3 | `MED-OPS-0003` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL available / empty outbox [MED-OPS-0003] | Major | Untested |
| 4 | `MED-OPS-0004` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL unavailable / clean startup [MED-OPS-0004] | Major | Untested |
| 5 | `MED-OPS-0005` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0005] | Major | Untested |
| 6 | `MED-OPS-0006` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0006] | Major | Untested |
| 7 | `MED-OPS-0007` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / broker unavailable / clean startup [MED-OPS-0007] | Major | Untested |
| 8 | `MED-OPS-0008` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / broker unavailable / restart after failure [MED-OPS-0008] | Major | Untested |
| 9 | `MED-OPS-0009` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / broker unavailable / empty outbox [MED-OPS-0009] | Major | Untested |
| 10 | `MED-OPS-0010` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / provider signature invalid / clean startup [MED-OPS-0010] | Major | Untested |
| 11 | `MED-OPS-0011` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0011] | Major | Untested |
| 12 | `MED-OPS-0012` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0012] | Major | Untested |
| 13 | `MED-OPS-0013` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / restart sau publish / clean startup [MED-OPS-0013] | Major | Untested |
| 14 | `MED-OPS-0014` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / restart sau publish / restart after failure [MED-OPS-0014] | Major | Untested |
| 15 | `MED-OPS-0015` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / restart sau publish / empty outbox [MED-OPS-0015] | Major | Untested |
| 16 | `MED-OPS-0016` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL available / clean startup [MED-OPS-0016] | Major | Untested |
| 17 | `MED-OPS-0017` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL available / restart after failure [MED-OPS-0017] | Major | Untested |
| 18 | `MED-OPS-0018` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL available / empty outbox [MED-OPS-0018] | Major | Untested |
| 19 | `MED-OPS-0019` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL unavailable / clean startup [MED-OPS-0019] | Major | Untested |
| 20 | `MED-OPS-0020` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0020] | Major | Untested |
| 21 | `MED-OPS-0021` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0021] | Major | Untested |
| 22 | `MED-OPS-0022` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / broker unavailable / clean startup [MED-OPS-0022] | Major | Untested |
| 23 | `MED-OPS-0023` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / broker unavailable / restart after failure [MED-OPS-0023] | Major | Untested |
| 24 | `MED-OPS-0024` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / broker unavailable / empty outbox [MED-OPS-0024] | Major | Untested |
| 25 | `MED-OPS-0025` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / provider signature invalid / clean startup [MED-OPS-0025] | Major | Untested |
| 26 | `MED-OPS-0026` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0026] | Major | Untested |
| 27 | `MED-OPS-0027` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0027] | Major | Untested |
| 28 | `MED-OPS-0028` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / restart sau publish / clean startup [MED-OPS-0028] | Major | Untested |
| 29 | `MED-OPS-0029` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / restart sau publish / restart after failure [MED-OPS-0029] | Major | Untested |
| 30 | `MED-OPS-0030` | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / restart sau publish / empty outbox [MED-OPS-0030] | Major | Untested |
| 31 | `MED-OPS-0031` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL available / clean startup [MED-OPS-0031] | Major | Untested |
| 32 | `MED-OPS-0032` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL available / restart after failure [MED-OPS-0032] | Major | Untested |
| 33 | `MED-OPS-0033` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL available / empty outbox [MED-OPS-0033] | Major | Untested |
| 34 | `MED-OPS-0034` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL unavailable / clean startup [MED-OPS-0034] | Major | Untested |
| 35 | `MED-OPS-0035` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0035] | Major | Untested |
| 36 | `MED-OPS-0036` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0036] | Major | Untested |
| 37 | `MED-OPS-0037` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / broker unavailable / clean startup [MED-OPS-0037] | Major | Untested |
| 38 | `MED-OPS-0038` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / broker unavailable / restart after failure [MED-OPS-0038] | Major | Untested |
| 39 | `MED-OPS-0039` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / broker unavailable / empty outbox [MED-OPS-0039] | Major | Untested |
| 40 | `MED-OPS-0040` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / provider signature invalid / clean startup [MED-OPS-0040] | Major | Untested |
| 41 | `MED-OPS-0041` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0041] | Major | Untested |
| 42 | `MED-OPS-0042` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0042] | Major | Untested |
| 43 | `MED-OPS-0043` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / restart sau publish / clean startup [MED-OPS-0043] | Major | Untested |
| 44 | `MED-OPS-0044` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / restart sau publish / restart after failure [MED-OPS-0044] | Major | Untested |
| 45 | `MED-OPS-0045` | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / restart sau publish / empty outbox [MED-OPS-0045] | Major | Untested |
| 46 | `MED-OPS-0046` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL available / clean startup [MED-OPS-0046] | Major | Untested |
| 47 | `MED-OPS-0047` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL available / restart after failure [MED-OPS-0047] | Major | Untested |
| 48 | `MED-OPS-0048` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL available / empty outbox [MED-OPS-0048] | Major | Untested |
| 49 | `MED-OPS-0049` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL unavailable / clean startup [MED-OPS-0049] | Major | Untested |
| 50 | `MED-OPS-0050` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0050] | Major | Untested |
| 51 | `MED-OPS-0051` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0051] | Major | Untested |
| 52 | `MED-OPS-0052` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / broker unavailable / clean startup [MED-OPS-0052] | Major | Untested |
| 53 | `MED-OPS-0053` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / broker unavailable / restart after failure [MED-OPS-0053] | Major | Untested |
| 54 | `MED-OPS-0054` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / broker unavailable / empty outbox [MED-OPS-0054] | Major | Untested |
| 55 | `MED-OPS-0055` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / provider signature invalid / clean startup [MED-OPS-0055] | Major | Untested |
| 56 | `MED-OPS-0056` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0056] | Major | Untested |
| 57 | `MED-OPS-0057` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0057] | Major | Untested |
| 58 | `MED-OPS-0058` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / restart sau publish / clean startup [MED-OPS-0058] | Major | Untested |
| 59 | `MED-OPS-0059` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / restart sau publish / restart after failure [MED-OPS-0059] | Major | Untested |
| 60 | `MED-OPS-0060` | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / restart sau publish / empty outbox [MED-OPS-0060] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. MED-OPS-0001 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL available / clean startup [MED-OPS-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0001 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL available / clean startup [MED-OPS-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / SQL available / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'SQL available' (clean startup): SQL kết nối bình thường. (khởi động sạch trên schema mới). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. MED-OPS-0002 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL available / restart after failure [MED-OPS-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0002 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL available / restart after failure [MED-OPS-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / SQL available / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'SQL available' (restart after failure): SQL kết nối bình thường. (còn bản tin Outbox chưa gửi được giữ lại trong SQL). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. MED-OPS-0003 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL available / empty outbox [MED-OPS-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0003 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL available / empty outbox [MED-OPS-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / SQL available / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'SQL available' (empty outbox): SQL kết nối bình thường. (bảng Outbox hiện không có bản ghi chờ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. MED-OPS-0004 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL unavailable / clean startup [MED-OPS-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0004 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL unavailable / clean startup [MED-OPS-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / SQL unavailable / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/media/upload-ticket khi SQL Server ngắt kết nối (clean startup): trả lỗi HTTP 500/503 an toàn, không trả ticket hay trạng thái hoàn tất giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. MED-OPS-0005 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0005 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / SQL unavailable / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/media/upload-ticket khi SQL Server ngắt kết nối (restart after failure): trả lỗi HTTP 500/503 an toàn, không trả ticket hay trạng thái hoàn tất giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. MED-OPS-0006 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0006 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / SQL unavailable / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/media/upload-ticket khi SQL Server ngắt kết nối (empty outbox): trả lỗi HTTP 500/503 an toàn, không trả ticket hay trạng thái hoàn tất giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. MED-OPS-0007 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / broker unavailable / clean startup [MED-OPS-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0007 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / broker unavailable / clean startup [MED-OPS-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / broker unavailable / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'broker unavailable' (clean startup): RabbitMQ tạm dừng, SQL vẫn hoạt động. (khởi động sạch trên schema mới). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. MED-OPS-0008 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / broker unavailable / restart after failure [MED-OPS-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0008 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / broker unavailable / restart after failure [MED-OPS-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / broker unavailable / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'broker unavailable' (restart after failure): RabbitMQ tạm dừng, SQL vẫn hoạt động. (còn bản tin Outbox chưa gửi được giữ lại trong SQL). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. MED-OPS-0009 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / broker unavailable / empty outbox [MED-OPS-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0009 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / broker unavailable / empty outbox [MED-OPS-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / broker unavailable / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'broker unavailable' (empty outbox): RabbitMQ tạm dừng, SQL vẫn hoạt động. (bảng Outbox hiện không có bản ghi chờ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. MED-OPS-0010 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / provider signature invalid / clean startup [MED-OPS-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0010 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / provider signature invalid / clean startup [MED-OPS-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / provider signature invalid / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'provider signature invalid' (clean startup): Chữ ký hoặc phản hồi provider không hợp lệ. (khởi động sạch trên schema mới). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. MED-OPS-0011 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0011 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / provider signature invalid / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'provider signature invalid' (restart after failure): Chữ ký hoặc phản hồi provider không hợp lệ. (còn bản tin Outbox chưa gửi được giữ lại trong SQL). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. MED-OPS-0012 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0012 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / provider signature invalid / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'provider signature invalid' (empty outbox): Chữ ký hoặc phản hồi provider không hợp lệ. (bảng Outbox hiện không có bản ghi chờ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. MED-OPS-0013 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / restart sau publish / clean startup [MED-OPS-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0013 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / restart sau publish / clean startup [MED-OPS-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / restart sau publish / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'restart sau publish' (clean startup): Khởi động lại tiến trình và phục hồi hàng đợi Outbox. (khởi động sạch trên schema mới). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. MED-OPS-0014 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / restart sau publish / restart after failure [MED-OPS-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0014 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / restart sau publish / restart after failure [MED-OPS-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / restart sau publish / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'restart sau publish' (restart after failure): Khởi động lại tiến trình và phục hồi hàng đợi Outbox. (còn bản tin Outbox chưa gửi được giữ lại trong SQL). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. MED-OPS-0015 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / restart sau publish / empty outbox [MED-OPS-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0015 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket] — service integration harness / restart sau publish / empty outbox [MED-OPS-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket với service integration harness / restart sau publish / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi POST /api/media/upload-ticket hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: POST /api/media/upload-ticket. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket trong kịch bản 'restart sau publish' (empty outbox): Khởi động lại tiến trình và phục hồi hàng đợi Outbox. (bảng Outbox hiện không có bản ghi chờ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. MED-OPS-0016 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL available / clean startup [MED-OPS-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0016 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL available / clean startup [MED-OPS-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / SQL available / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket/{id}/complete trong kịch bản 'SQL available' (clean startup): SQL kết nối bình thường. (khởi động sạch trên schema mới). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. MED-OPS-0017 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL available / restart after failure [MED-OPS-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0017 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL available / restart after failure [MED-OPS-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / SQL available / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket/{id}/complete trong kịch bản 'SQL available' (restart after failure): SQL kết nối bình thường. (còn bản tin Outbox chưa gửi được giữ lại trong SQL). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. MED-OPS-0018 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL available / empty outbox [MED-OPS-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0018 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL available / empty outbox [MED-OPS-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / SQL available / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket/{id}/complete trong kịch bản 'SQL available' (empty outbox): SQL kết nối bình thường. (bảng Outbox hiện không có bản ghi chờ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. MED-OPS-0019 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL unavailable / clean startup [MED-OPS-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0019 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL unavailable / clean startup [MED-OPS-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / SQL unavailable / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/media/upload-ticket/{id}/complete khi SQL Server ngắt kết nối (clean startup): trả lỗi HTTP 500/503 an toàn, không trả ticket hay trạng thái hoàn tất giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. MED-OPS-0020 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0020 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / SQL unavailable / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/media/upload-ticket/{id}/complete khi SQL Server ngắt kết nối (restart after failure): trả lỗi HTTP 500/503 an toàn, không trả ticket hay trạng thái hoàn tất giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. MED-OPS-0021 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0021 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / SQL unavailable / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/media/upload-ticket/{id}/complete khi SQL Server ngắt kết nối (empty outbox): trả lỗi HTTP 500/503 an toàn, không trả ticket hay trạng thái hoàn tất giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. MED-OPS-0022 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / broker unavailable / clean startup [MED-OPS-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0022 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / broker unavailable / clean startup [MED-OPS-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / broker unavailable / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket/{id}/complete trong kịch bản 'broker unavailable' (clean startup): RabbitMQ tạm dừng, SQL vẫn hoạt động. (khởi động sạch trên schema mới). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. MED-OPS-0023 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / broker unavailable / restart after failure [MED-OPS-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0023 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / broker unavailable / restart after failure [MED-OPS-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / broker unavailable / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket/{id}/complete trong kịch bản 'broker unavailable' (restart after failure): RabbitMQ tạm dừng, SQL vẫn hoạt động. (còn bản tin Outbox chưa gửi được giữ lại trong SQL). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. MED-OPS-0024 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / broker unavailable / empty outbox [MED-OPS-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0024 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / broker unavailable / empty outbox [MED-OPS-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / broker unavailable / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket/{id}/complete trong kịch bản 'broker unavailable' (empty outbox): RabbitMQ tạm dừng, SQL vẫn hoạt động. (bảng Outbox hiện không có bản ghi chờ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. MED-OPS-0025 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / provider signature invalid / clean startup [MED-OPS-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0025 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / provider signature invalid / clean startup [MED-OPS-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / provider signature invalid / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/media/upload-ticket/{id}/complete với chữ ký Cloudinary giả mạo (clean startup): từ chối HTTP 400 Bad Request; không đánh dấu complete và không ghi MediaOutboxMessages. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. MED-OPS-0026 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0026 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / provider signature invalid / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/media/upload-ticket/{id}/complete với chữ ký Cloudinary giả mạo (restart after failure): từ chối HTTP 400 Bad Request; không đánh dấu complete và không ghi MediaOutboxMessages. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. MED-OPS-0027 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0027 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / provider signature invalid / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Gọi POST /api/media/upload-ticket/{id}/complete với chữ ký Cloudinary giả mạo (empty outbox): từ chối HTTP 400 Bad Request; không đánh dấu complete và không ghi MediaOutboxMessages. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. MED-OPS-0028 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / restart sau publish / clean startup [MED-OPS-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0028 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / restart sau publish / clean startup [MED-OPS-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / restart sau publish / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket/{id}/complete trong kịch bản 'restart sau publish' (clean startup): Khởi động lại tiến trình và phục hồi hàng đợi Outbox. (khởi động sạch trên schema mới). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. MED-OPS-0029 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / restart sau publish / restart after failure [MED-OPS-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0029 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / restart sau publish / restart after failure [MED-OPS-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / restart sau publish / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket/{id}/complete trong kịch bản 'restart sau publish' (restart after failure): Khởi động lại tiến trình và phục hồi hàng đợi Outbox. (còn bản tin Outbox chưa gửi được giữ lại trong SQL). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. MED-OPS-0030 — Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / restart sau publish / empty outbox [MED-OPS-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0030 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [POST /api/media/upload-ticket/{id}/complete] — service integration harness / restart sau publish / empty outbox [MED-OPS-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại POST /api/media/upload-ticket/{id}/complete với service integration harness / restart sau publish / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi POST /api/media/upload-ticket/{id}/complete hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: POST /api/media/upload-ticket/{id}/complete. |
| 8 | **Kết quả mong đợi** | Thực thi POST /api/media/upload-ticket/{id}/complete trong kịch bản 'restart sau publish' (empty outbox): Khởi động lại tiến trình và phục hồi hàng đợi Outbox. (bảng Outbox hiện không có bản ghi chờ). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. MED-OPS-0031 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL available / clean startup [MED-OPS-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0031 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL available / clean startup [MED-OPS-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / SQL available / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'SQL available' (clean startup): xử lý đúng hàng đợi (publish at-least-once và cập nhật PublishedAtUtc chuẩn xác). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. MED-OPS-0032 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL available / restart after failure [MED-OPS-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0032 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL available / restart after failure [MED-OPS-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / SQL available / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'SQL available' (restart after failure): xử lý đúng hàng đợi (publish at-least-once và cập nhật PublishedAtUtc chuẩn xác). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. MED-OPS-0033 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL available / empty outbox [MED-OPS-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0033 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL available / empty outbox [MED-OPS-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / SQL available / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'SQL available' (empty outbox): xử lý đúng hàng đợi (không phát sinh message thừa khi rỗng). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. MED-OPS-0034 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL unavailable / clean startup [MED-OPS-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0034 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL unavailable / clean startup [MED-OPS-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / SQL unavailable / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'SQL unavailable' (clean startup): không đánh dấu giả PublishedAtUtc; bản tin chờ tiếp tục được bảo toàn để retry ở chu kỳ sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. MED-OPS-0035 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0035 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / SQL unavailable / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'SQL unavailable' (restart after failure): không đánh dấu giả PublishedAtUtc; bản tin chờ tiếp tục được bảo toàn để retry ở chu kỳ sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. MED-OPS-0036 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0036 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / SQL unavailable / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'SQL unavailable' (empty outbox): không đánh dấu giả PublishedAtUtc; bản tin chờ tiếp tục được bảo toàn để retry ở chu kỳ sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. MED-OPS-0037 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / broker unavailable / clean startup [MED-OPS-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0037 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / broker unavailable / clean startup [MED-OPS-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / broker unavailable / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'broker unavailable' (clean startup): không đánh dấu giả PublishedAtUtc; bản tin chờ tiếp tục được bảo toàn để retry ở chu kỳ sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. MED-OPS-0038 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / broker unavailable / restart after failure [MED-OPS-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0038 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / broker unavailable / restart after failure [MED-OPS-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / broker unavailable / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'broker unavailable' (restart after failure): không đánh dấu giả PublishedAtUtc; bản tin chờ tiếp tục được bảo toàn để retry ở chu kỳ sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. MED-OPS-0039 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / broker unavailable / empty outbox [MED-OPS-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0039 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / broker unavailable / empty outbox [MED-OPS-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / broker unavailable / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'broker unavailable' (empty outbox): không đánh dấu giả PublishedAtUtc; bản tin chờ tiếp tục được bảo toàn để retry ở chu kỳ sau. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. MED-OPS-0040 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / provider signature invalid / clean startup [MED-OPS-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0040 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / provider signature invalid / clean startup [MED-OPS-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / provider signature invalid / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'provider signature invalid' (clean startup): xử lý đúng hàng đợi (publish at-least-once và cập nhật PublishedAtUtc chuẩn xác). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. MED-OPS-0041 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0041 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / provider signature invalid / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'provider signature invalid' (restart after failure): xử lý đúng hàng đợi (publish at-least-once và cập nhật PublishedAtUtc chuẩn xác). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. MED-OPS-0042 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0042 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / provider signature invalid / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'provider signature invalid' (empty outbox): xử lý đúng hàng đợi (không phát sinh message thừa khi rỗng). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. MED-OPS-0043 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / restart sau publish / clean startup [MED-OPS-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0043 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / restart sau publish / clean startup [MED-OPS-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / restart sau publish / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'restart sau publish' (clean startup): xử lý đúng hàng đợi (publish at-least-once và cập nhật PublishedAtUtc chuẩn xác). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. MED-OPS-0044 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / restart sau publish / restart after failure [MED-OPS-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0044 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / restart sau publish / restart after failure [MED-OPS-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / restart sau publish / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'restart sau publish' (restart after failure): xử lý đúng hàng đợi (publish at-least-once và cập nhật PublishedAtUtc chuẩn xác). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. MED-OPS-0045 — Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / restart sau publish / empty outbox [MED-OPS-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0045 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [PublishBatchAsync MediaOutboxPublisher] — service integration harness / restart sau publish / empty outbox [MED-OPS-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại PublishBatchAsync MediaOutboxPublisher với service integration harness / restart sau publish / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi PublishBatchAsync MediaOutboxPublisher hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: PublishBatchAsync MediaOutboxPublisher. |
| 8 | **Kết quả mong đợi** | Chạy MediaOutboxPublisher.PublishBatchAsync khi 'restart sau publish' (empty outbox): xử lý đúng hàng đợi (không phát sinh message thừa khi rỗng). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. MED-OPS-0046 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL available / clean startup [MED-OPS-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0046 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL available / clean startup [MED-OPS-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / SQL available / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'SQL available' (clean startup): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. MED-OPS-0047 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL available / restart after failure [MED-OPS-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0047 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL available / restart after failure [MED-OPS-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / SQL available / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'SQL available' (restart after failure): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. MED-OPS-0048 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL available / empty outbox [MED-OPS-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0048 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL available / empty outbox [MED-OPS-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / SQL available / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: database can connect; dependencies ready. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL available' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database can connect; dependencies ready. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'SQL available' (empty outbox): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. MED-OPS-0049 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL unavailable / clean startup [MED-OPS-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0049 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL unavailable / clean startup [MED-OPS-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / SQL unavailable / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health khi SQL không kết nối được (clean startup): trả HTTP 503 Unhealthy, phản ánh chính xác sự cố kết nối MediaDbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. MED-OPS-0050 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0050 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL unavailable / restart after failure [MED-OPS-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / SQL unavailable / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health khi SQL không kết nối được (restart after failure): trả HTTP 503 Unhealthy, phản ánh chính xác sự cố kết nối MediaDbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. MED-OPS-0051 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0051 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / SQL unavailable / empty outbox [MED-OPS-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / SQL unavailable / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: database connection refused / timeout. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'SQL unavailable' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: database connection refused / timeout. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health khi SQL không kết nối được (empty outbox): trả HTTP 503 Unhealthy, phản ánh chính xác sự cố kết nối MediaDbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. MED-OPS-0052 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / broker unavailable / clean startup [MED-OPS-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0052 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / broker unavailable / clean startup [MED-OPS-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / broker unavailable / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'broker unavailable' (clean startup): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. MED-OPS-0053 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / broker unavailable / restart after failure [MED-OPS-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0053 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / broker unavailable / restart after failure [MED-OPS-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / broker unavailable / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'broker unavailable' (restart after failure): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. MED-OPS-0054 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / broker unavailable / empty outbox [MED-OPS-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0054 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / broker unavailable / empty outbox [MED-OPS-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / broker unavailable / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: SQL healthy nhưng RabbitMQ connection refused. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'broker unavailable' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: SQL healthy nhưng RabbitMQ connection refused. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'broker unavailable' (empty outbox): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. MED-OPS-0055 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / provider signature invalid / clean startup [MED-OPS-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0055 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / provider signature invalid / clean startup [MED-OPS-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / provider signature invalid / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'provider signature invalid' (clean startup): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. MED-OPS-0056 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0056 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / provider signature invalid / restart after failure [MED-OPS-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / provider signature invalid / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'provider signature invalid' (restart after failure): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. MED-OPS-0057 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0057 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / provider signature invalid / empty outbox [MED-OPS-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / provider signature invalid / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: Cloudinary signature/config mismatch. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'provider signature invalid' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: Cloudinary signature/config mismatch. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'provider signature invalid' (empty outbox): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. MED-OPS-0058 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / restart sau publish / clean startup [MED-OPS-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0058 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / restart sau publish / clean startup [MED-OPS-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / restart sau publish / clean startup. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: fresh SQL schema; RabbitMQ ready. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (clean startup). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: fresh SQL schema; RabbitMQ ready. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'restart sau publish' (clean startup): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. MED-OPS-0059 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / restart sau publish / restart after failure [MED-OPS-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0059 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / restart sau publish / restart after failure [MED-OPS-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / restart sau publish / restart after failure. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: pending MediaOutboxMessages rows retained in SQL. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (restart after failure). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: pending MediaOutboxMessages rows retained in SQL. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'restart sau publish' (restart after failure): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. MED-OPS-0060 — Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / restart sau publish / empty outbox [MED-OPS-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | MED-OPS-0060 |
| 3 | **Tên kiểm thử** | Media health, persistence và outbox khi dependency lỗi [GET /health] — service integration harness / restart sau publish / empty outbox [MED-OPS-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Media health, persistence và outbox khi dependency lỗi tại GET /health với service integration harness / restart sau publish / empty outbox. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: 0 pending rows in MediaOutboxMessages. 2) Cấu hình actor/context service integration harness và message/request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. 3) Gọi GET /health hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'restart sau publish' (empty outbox). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: service integration harness; auth: test host / no production credentials. Request: process restart ngay giữa chu kỳ publish và mark PublishedAtUtc. Fixture/precondition: 0 pending rows in MediaOutboxMessages. Route/action: GET /health. |
| 8 | **Kết quả mong đợi** | Gọi GET /health trong điều kiện 'restart sau publish' (empty outbox): MediaDbContext khả dụng nên trả HTTP 200 Healthy. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/media/Program.cs; MediaOutboxPublisher; MediaDbContext; MediaController. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
