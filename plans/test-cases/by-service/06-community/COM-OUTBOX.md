# COM-OUTBOX — Community outbox/import

- **Service / Thư mục:** `06-community` — Community - Feedback - Share
- **Mã nguồn đối chiếu:** `services/community/`
- **Tổng số test case:** **80** (`Critical`: 0 · `Major`: 80 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `COM-OUTBOX-0001` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0001] | Major | Untested |
| 2 | `COM-OUTBOX-0002` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / marker complete [COM-OUTBOX-0002] | Major | Untested |
| 3 | `COM-OUTBOX-0003` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / empty source [COM-OUTBOX-0003] | Major | Untested |
| 4 | `COM-OUTBOX-0004` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / connection restored [COM-OUTBOX-0004] | Major | Untested |
| 5 | `COM-OUTBOX-0005` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / malformed event [COM-OUTBOX-0005] | Major | Untested |
| 6 | `COM-OUTBOX-0006` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0006] | Major | Untested |
| 7 | `COM-OUTBOX-0007` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0007] | Major | Untested |
| 8 | `COM-OUTBOX-0008` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0008] | Major | Untested |
| 9 | `COM-OUTBOX-0009` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0009] | Major | Untested |
| 10 | `COM-OUTBOX-0010` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0010] | Major | Untested |
| 11 | `COM-OUTBOX-0011` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0011] | Major | Untested |
| 12 | `COM-OUTBOX-0012` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0012] | Major | Untested |
| 13 | `COM-OUTBOX-0013` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0013] | Major | Untested |
| 14 | `COM-OUTBOX-0014` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0014] | Major | Untested |
| 15 | `COM-OUTBOX-0015` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0015] | Major | Untested |
| 16 | `COM-OUTBOX-0016` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0016] | Major | Untested |
| 17 | `COM-OUTBOX-0017` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0017] | Major | Untested |
| 18 | `COM-OUTBOX-0018` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0018] | Major | Untested |
| 19 | `COM-OUTBOX-0019` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0019] | Major | Untested |
| 20 | `COM-OUTBOX-0020` | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0020] | Major | Untested |
| 21 | `COM-OUTBOX-0021` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0021] | Major | Untested |
| 22 | `COM-OUTBOX-0022` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / marker complete [COM-OUTBOX-0022] | Major | Untested |
| 23 | `COM-OUTBOX-0023` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / empty source [COM-OUTBOX-0023] | Major | Untested |
| 24 | `COM-OUTBOX-0024` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / connection restored [COM-OUTBOX-0024] | Major | Untested |
| 25 | `COM-OUTBOX-0025` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / malformed event [COM-OUTBOX-0025] | Major | Untested |
| 26 | `COM-OUTBOX-0026` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0026] | Major | Untested |
| 27 | `COM-OUTBOX-0027` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0027] | Major | Untested |
| 28 | `COM-OUTBOX-0028` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0028] | Major | Untested |
| 29 | `COM-OUTBOX-0029` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0029] | Major | Untested |
| 30 | `COM-OUTBOX-0030` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0030] | Major | Untested |
| 31 | `COM-OUTBOX-0031` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0031] | Major | Untested |
| 32 | `COM-OUTBOX-0032` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0032] | Major | Untested |
| 33 | `COM-OUTBOX-0033` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0033] | Major | Untested |
| 34 | `COM-OUTBOX-0034` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0034] | Major | Untested |
| 35 | `COM-OUTBOX-0035` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0035] | Major | Untested |
| 36 | `COM-OUTBOX-0036` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0036] | Major | Untested |
| 37 | `COM-OUTBOX-0037` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0037] | Major | Untested |
| 38 | `COM-OUTBOX-0038` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0038] | Major | Untested |
| 39 | `COM-OUTBOX-0039` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0039] | Major | Untested |
| 40 | `COM-OUTBOX-0040` | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0040] | Major | Untested |
| 41 | `COM-OUTBOX-0041` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0041] | Major | Untested |
| 42 | `COM-OUTBOX-0042` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / marker complete [COM-OUTBOX-0042] | Major | Untested |
| 43 | `COM-OUTBOX-0043` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / empty source [COM-OUTBOX-0043] | Major | Untested |
| 44 | `COM-OUTBOX-0044` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / connection restored [COM-OUTBOX-0044] | Major | Untested |
| 45 | `COM-OUTBOX-0045` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / malformed event [COM-OUTBOX-0045] | Major | Untested |
| 46 | `COM-OUTBOX-0046` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0046] | Major | Untested |
| 47 | `COM-OUTBOX-0047` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0047] | Major | Untested |
| 48 | `COM-OUTBOX-0048` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0048] | Major | Untested |
| 49 | `COM-OUTBOX-0049` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0049] | Major | Untested |
| 50 | `COM-OUTBOX-0050` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0050] | Major | Untested |
| 51 | `COM-OUTBOX-0051` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0051] | Major | Untested |
| 52 | `COM-OUTBOX-0052` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0052] | Major | Untested |
| 53 | `COM-OUTBOX-0053` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0053] | Major | Untested |
| 54 | `COM-OUTBOX-0054` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0054] | Major | Untested |
| 55 | `COM-OUTBOX-0055` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0055] | Major | Untested |
| 56 | `COM-OUTBOX-0056` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0056] | Major | Untested |
| 57 | `COM-OUTBOX-0057` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0057] | Major | Untested |
| 58 | `COM-OUTBOX-0058` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0058] | Major | Untested |
| 59 | `COM-OUTBOX-0059` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0059] | Major | Untested |
| 60 | `COM-OUTBOX-0060` | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0060] | Major | Untested |
| 61 | `COM-OUTBOX-0061` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0061] | Major | Untested |
| 62 | `COM-OUTBOX-0062` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / marker complete [COM-OUTBOX-0062] | Major | Untested |
| 63 | `COM-OUTBOX-0063` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / empty source [COM-OUTBOX-0063] | Major | Untested |
| 64 | `COM-OUTBOX-0064` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / connection restored [COM-OUTBOX-0064] | Major | Untested |
| 65 | `COM-OUTBOX-0065` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / malformed event [COM-OUTBOX-0065] | Major | Untested |
| 66 | `COM-OUTBOX-0066` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0066] | Major | Untested |
| 67 | `COM-OUTBOX-0067` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0067] | Major | Untested |
| 68 | `COM-OUTBOX-0068` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0068] | Major | Untested |
| 69 | `COM-OUTBOX-0069` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0069] | Major | Untested |
| 70 | `COM-OUTBOX-0070` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0070] | Major | Untested |
| 71 | `COM-OUTBOX-0071` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0071] | Major | Untested |
| 72 | `COM-OUTBOX-0072` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0072] | Major | Untested |
| 73 | `COM-OUTBOX-0073` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0073] | Major | Untested |
| 74 | `COM-OUTBOX-0074` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0074] | Major | Untested |
| 75 | `COM-OUTBOX-0075` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0075] | Major | Untested |
| 76 | `COM-OUTBOX-0076` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0076] | Major | Untested |
| 77 | `COM-OUTBOX-0077` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0077] | Major | Untested |
| 78 | `COM-OUTBOX-0078` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0078] | Major | Untested |
| 79 | `COM-OUTBOX-0079` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0079] | Major | Untested |
| 80 | `COM-OUTBOX-0080` | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0080] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. COM-OUTBOX-0001 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0001 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / commit thành công / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: same command/event replayed. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 2. COM-OUTBOX-0002 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / marker complete [COM-OUTBOX-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0002 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / marker complete [COM-OUTBOX-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / commit thành công / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: same import executed again. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 3. COM-OUTBOX-0003 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / empty source [COM-OUTBOX-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0003 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / empty source [COM-OUTBOX-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / commit thành công / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: zero legacy rows. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 4. COM-OUTBOX-0004 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / connection restored [COM-OUTBOX-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0004 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / connection restored [COM-OUTBOX-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / commit thành công / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 5. COM-OUTBOX-0005 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / malformed event [COM-OUTBOX-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0005 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / commit thành công / malformed event [COM-OUTBOX-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / commit thành công / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: missing identifier or invalid JSON. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 6. COM-OUTBOX-0006 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0006 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / lỗi save outbox / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: same command/event replayed. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 7. COM-OUTBOX-0007 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0007 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / lỗi save outbox / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: same import executed again. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 8. COM-OUTBOX-0008 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0008 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / lỗi save outbox / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: zero legacy rows. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 9. COM-OUTBOX-0009 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0009 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / lỗi save outbox / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 10. COM-OUTBOX-0010 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0010 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / lỗi save outbox / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: missing identifier or invalid JSON. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 11. COM-OUTBOX-0011 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0011 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / Rabbit broker unavailable / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: same command/event replayed. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 12. COM-OUTBOX-0012 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0012 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / Rabbit broker unavailable / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: same import executed again. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 13. COM-OUTBOX-0013 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0013 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / Rabbit broker unavailable / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: zero legacy rows. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 14. COM-OUTBOX-0014 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0014 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / Rabbit broker unavailable / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 15. COM-OUTBOX-0015 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0015 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / Rabbit broker unavailable / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: missing identifier or invalid JSON. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 16. COM-OUTBOX-0016 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0016 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / legacy marker absent / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: same command/event replayed. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 17. COM-OUTBOX-0017 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0017 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / legacy marker absent / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: same import executed again. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 18. COM-OUTBOX-0018 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0018 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / legacy marker absent / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: zero legacy rows. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 19. COM-OUTBOX-0019 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0019 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / legacy marker absent / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 20. COM-OUTBOX-0020 — Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0020 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [CreateFeedbackAsync feedback + outbox] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại CreateFeedbackAsync feedback + outbox với integration harness / legacy marker absent / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi CreateFeedbackAsync feedback + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: missing identifier or invalid JSON. Route/action: CreateFeedbackAsync feedback + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 21. COM-OUTBOX-0021 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0021 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / commit thành công / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: same command/event replayed. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 22. COM-OUTBOX-0022 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / marker complete [COM-OUTBOX-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0022 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / marker complete [COM-OUTBOX-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / commit thành công / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: same import executed again. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 23. COM-OUTBOX-0023 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / empty source [COM-OUTBOX-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0023 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / empty source [COM-OUTBOX-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / commit thành công / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: zero legacy rows. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 24. COM-OUTBOX-0024 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / connection restored [COM-OUTBOX-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0024 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / connection restored [COM-OUTBOX-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / commit thành công / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 25. COM-OUTBOX-0025 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / malformed event [COM-OUTBOX-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0025 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / commit thành công / malformed event [COM-OUTBOX-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / commit thành công / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: missing identifier or invalid JSON. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 26. COM-OUTBOX-0026 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0026 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / lỗi save outbox / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: same command/event replayed. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 27. COM-OUTBOX-0027 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0027 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / lỗi save outbox / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: same import executed again. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 28. COM-OUTBOX-0028 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0028 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / lỗi save outbox / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: zero legacy rows. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 29. COM-OUTBOX-0029 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0029 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / lỗi save outbox / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 30. COM-OUTBOX-0030 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0030 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / lỗi save outbox / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: missing identifier or invalid JSON. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 31. COM-OUTBOX-0031 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0031 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / Rabbit broker unavailable / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: same command/event replayed. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 32. COM-OUTBOX-0032 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0032 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / Rabbit broker unavailable / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: same import executed again. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 33. COM-OUTBOX-0033 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0033 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / Rabbit broker unavailable / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: zero legacy rows. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 34. COM-OUTBOX-0034 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0034 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / Rabbit broker unavailable / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 35. COM-OUTBOX-0035 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0035 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / Rabbit broker unavailable / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: missing identifier or invalid JSON. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 36. COM-OUTBOX-0036 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0036 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / legacy marker absent / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: same command/event replayed. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 37. COM-OUTBOX-0037 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0037 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / legacy marker absent / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: same import executed again. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 38. COM-OUTBOX-0038 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0038 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / legacy marker absent / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: zero legacy rows. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 39. COM-OUTBOX-0039 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0039 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / legacy marker absent / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 40. COM-OUTBOX-0040 — Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0040 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [DeleteAsync feedback delete + outbox] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại DeleteAsync feedback delete + outbox với integration harness / legacy marker absent / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi DeleteAsync feedback delete + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: missing identifier or invalid JSON. Route/action: DeleteAsync feedback delete + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 41. COM-OUTBOX-0041 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0041 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / commit thành công / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: same command/event replayed. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 42. COM-OUTBOX-0042 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / marker complete [COM-OUTBOX-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0042 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / marker complete [COM-OUTBOX-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / commit thành công / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: same import executed again. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 43. COM-OUTBOX-0043 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / empty source [COM-OUTBOX-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0043 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / empty source [COM-OUTBOX-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / commit thành công / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: zero legacy rows. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 44. COM-OUTBOX-0044 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / connection restored [COM-OUTBOX-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0044 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / connection restored [COM-OUTBOX-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / commit thành công / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 45. COM-OUTBOX-0045 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / malformed event [COM-OUTBOX-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0045 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / commit thành công / malformed event [COM-OUTBOX-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / commit thành công / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: missing identifier or invalid JSON. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 46. COM-OUTBOX-0046 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0046 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / lỗi save outbox / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: same command/event replayed. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 47. COM-OUTBOX-0047 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0047 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / lỗi save outbox / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: same import executed again. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 48. COM-OUTBOX-0048 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0048 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / lỗi save outbox / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: zero legacy rows. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 49. COM-OUTBOX-0049 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0049 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / lỗi save outbox / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 50. COM-OUTBOX-0050 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0050 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / lỗi save outbox / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: missing identifier or invalid JSON. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 51. COM-OUTBOX-0051 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0051 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / Rabbit broker unavailable / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: same command/event replayed. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 52. COM-OUTBOX-0052 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0052 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / Rabbit broker unavailable / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: same import executed again. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 53. COM-OUTBOX-0053 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0053 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / Rabbit broker unavailable / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: zero legacy rows. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 54. COM-OUTBOX-0054 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0054 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / Rabbit broker unavailable / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 55. COM-OUTBOX-0055 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0055 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / Rabbit broker unavailable / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: missing identifier or invalid JSON. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 56. COM-OUTBOX-0056 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0056 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / legacy marker absent / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: same command/event replayed. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 57. COM-OUTBOX-0057 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0057 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / legacy marker absent / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: same import executed again. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 58. COM-OUTBOX-0058 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0058 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / legacy marker absent / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: zero legacy rows. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 59. COM-OUTBOX-0059 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0059 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / legacy marker absent / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 60. COM-OUTBOX-0060 — Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0060 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [RecordShareAsync share + outbox] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại RecordShareAsync share + outbox với integration harness / legacy marker absent / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi RecordShareAsync share + outbox hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: missing identifier or invalid JSON. Route/action: RecordShareAsync share + outbox. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 61. COM-OUTBOX-0061 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0061 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / retry sau lỗi [COM-OUTBOX-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / commit thành công / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: same command/event replayed. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 62. COM-OUTBOX-0062 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / marker complete [COM-OUTBOX-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0062 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / marker complete [COM-OUTBOX-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / commit thành công / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: same import executed again. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 63. COM-OUTBOX-0063 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / empty source [COM-OUTBOX-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0063 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / empty source [COM-OUTBOX-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / commit thành công / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: zero legacy rows. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 64. COM-OUTBOX-0064 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / connection restored [COM-OUTBOX-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0064 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / connection restored [COM-OUTBOX-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / commit thành công / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 65. COM-OUTBOX-0065 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / malformed event [COM-OUTBOX-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0065 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / commit thành công / malformed event [COM-OUTBOX-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / commit thành công / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: SQL transaction succeeds; outbox publish enabled. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'commit thành công' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: SQL transaction succeeds; outbox publish enabled. Fixture/precondition: missing identifier or invalid JSON. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | domain row + exactly one matching outbox record committed. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 66. COM-OUTBOX-0066 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0066 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / retry sau lỗi [COM-OUTBOX-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / lỗi save outbox / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: same command/event replayed. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 67. COM-OUTBOX-0067 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0067 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / marker complete [COM-OUTBOX-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / lỗi save outbox / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: same import executed again. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 68. COM-OUTBOX-0068 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0068 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / empty source [COM-OUTBOX-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / lỗi save outbox / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: zero legacy rows. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 69. COM-OUTBOX-0069 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0069 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / connection restored [COM-OUTBOX-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / lỗi save outbox / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 70. COM-OUTBOX-0070 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0070 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / lỗi save outbox / malformed event [COM-OUTBOX-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / lỗi save outbox / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: force second SaveChanges failure. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'lỗi save outbox' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: force second SaveChanges failure. Fixture/precondition: missing identifier or invalid JSON. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | transaction rollback prevents orphan domain row. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 71. COM-OUTBOX-0071 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0071 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / retry sau lỗi [COM-OUTBOX-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / Rabbit broker unavailable / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: same command/event replayed. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 72. COM-OUTBOX-0072 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0072 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / marker complete [COM-OUTBOX-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / Rabbit broker unavailable / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: same import executed again. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 73. COM-OUTBOX-0073 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0073 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / empty source [COM-OUTBOX-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / Rabbit broker unavailable / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: zero legacy rows. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 74. COM-OUTBOX-0074 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0074 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / connection restored [COM-OUTBOX-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / Rabbit broker unavailable / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 75. COM-OUTBOX-0075 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0075 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / Rabbit broker unavailable / malformed event [COM-OUTBOX-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / Rabbit broker unavailable / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: outbox publisher receives connection failure. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'Rabbit broker unavailable' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: outbox publisher receives connection failure. Fixture/precondition: missing identifier or invalid JSON. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | row remains pending with attempt/error; later retry publishes once. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 76. COM-OUTBOX-0076 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0076 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / retry sau lỗi [COM-OUTBOX-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / legacy marker absent / retry sau lỗi. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same command/event replayed. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (retry sau lỗi). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: same command/event replayed. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: không mất record; không nhân đôi projection ngoài contract. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 77. COM-OUTBOX-0077 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0077 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / marker complete [COM-OUTBOX-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / legacy marker absent / marker complete. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: same import executed again. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (marker complete). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: same import executed again. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: no duplicate feedback/share baseline. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 78. COM-OUTBOX-0078 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0078 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / empty source [COM-OUTBOX-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / legacy marker absent / empty source. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: zero legacy rows. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (empty source). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: zero legacy rows. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: successful empty import still has deterministic marker semantics. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 79. COM-OUTBOX-0079 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0079 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / connection restored [COM-OUTBOX-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / legacy marker absent / connection restored. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: SQL/Rabbit returns after outage. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (connection restored). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: SQL/Rabbit returns after outage. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: pending work resumes and published state persists. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |

### 80. COM-OUTBOX-0080 — Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | COM-OUTBOX-0080 |
| 3 | **Tên kiểm thử** | Community outbox, share count và legacy import [ImportAsync CommunityLegacyImporter] — integration harness / legacy marker absent / malformed event [COM-OUTBOX-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra Community outbox, share count và legacy import tại ImportAsync CommunityLegacyImporter với integration harness / legacy marker absent / malformed event. Xác nhận response/UI, phân quyền và side effect đúng theo fixture; không chấp nhận partial write hoặc rò dữ liệu ngoài scope. |
| 5 | **Môi trường kiểm thử** | Môi trường integration test cô lập; test SQL database, RabbitMQ hoặc transport fake; fixed clock; capture outbox, attempt/ACK/DLQ; không dùng secret production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo test harness và fixture: missing identifier or invalid JSON. 2) Cấu hình actor/context integration harness và message/request: source feedback/share baseline + empty destination. 3) Gọi ImportAsync CommunityLegacyImporter hoặc chạy worker/publisher đúng một lần; capture message ID, ACK/NACK/retry. 4) Đọc lại SQL/outbox/projection và đối chiếu kết quả cho nhánh 'legacy marker absent' (malformed event). 5) Lưu log đã scrub và bằng chứng retry/idempotency. |
| 7 | **Dữ liệu để kiểm thử** | Actor: integration harness; auth: service fixture / SQL transaction. Request: source feedback/share baseline + empty destination. Fixture/precondition: missing identifier or invalid JSON. Route/action: ImportAsync CommunityLegacyImporter. |
| 8 | **Kết quả mong đợi** | import preserves source ID/count and writes completion marker. Fixture assertion: no incorrect projection; retry/dead-letter behavior observable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: services/community/Services/CommunityApplicationService.cs; CommunityLegacyImporter; CommunityOutboxPublisher. Expected result follows current source/API contract; record any acceptance gap as a defect or contract question. Case design; chưa chạy. |
