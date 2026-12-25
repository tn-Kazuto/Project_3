# PAY-IMPORT — Import dữ liệu legacy Payment

- **Service / Thư mục:** `03-payment` — Payment
- **Mã nguồn đối chiếu:** `services/payment/`
- **Tổng số test case:** **40** (`Critical`: 0 · `Major`: 40 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `PAY-IMPORT-0001` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=empty destination and no marker [PAY-IMPORT-0001] | Major | Untested |
| 2 | `PAY-IMPORT-0002` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0002] | Major | Untested |
| 3 | `PAY-IMPORT-0003` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0003] | Major | Untested |
| 4 | `PAY-IMPORT-0004` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0004] | Major | Untested |
| 5 | `PAY-IMPORT-0005` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=empty destination and no marker [PAY-IMPORT-0005] | Major | Untested |
| 6 | `PAY-IMPORT-0006` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0006] | Major | Untested |
| 7 | `PAY-IMPORT-0007` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0007] | Major | Untested |
| 8 | `PAY-IMPORT-0008` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0008] | Major | Untested |
| 9 | `PAY-IMPORT-0009` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=empty destination and no marker [PAY-IMPORT-0009] | Major | Untested |
| 10 | `PAY-IMPORT-0010` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0010] | Major | Untested |
| 11 | `PAY-IMPORT-0011` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0011] | Major | Untested |
| 12 | `PAY-IMPORT-0012` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0012] | Major | Untested |
| 13 | `PAY-IMPORT-0013` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=empty destination and no marker [PAY-IMPORT-0013] | Major | Untested |
| 14 | `PAY-IMPORT-0014` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0014] | Major | Untested |
| 15 | `PAY-IMPORT-0015` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0015] | Major | Untested |
| 16 | `PAY-IMPORT-0016` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0016] | Major | Untested |
| 17 | `PAY-IMPORT-0017` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=empty destination and no marker [PAY-IMPORT-0017] | Major | Untested |
| 18 | `PAY-IMPORT-0018` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0018] | Major | Untested |
| 19 | `PAY-IMPORT-0019` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0019] | Major | Untested |
| 20 | `PAY-IMPORT-0020` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0020] | Major | Untested |
| 21 | `PAY-IMPORT-0021` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=empty destination and no marker [PAY-IMPORT-0021] | Major | Untested |
| 22 | `PAY-IMPORT-0022` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0022] | Major | Untested |
| 23 | `PAY-IMPORT-0023` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0023] | Major | Untested |
| 24 | `PAY-IMPORT-0024` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0024] | Major | Untested |
| 25 | `PAY-IMPORT-0025` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=empty destination and no marker [PAY-IMPORT-0025] | Major | Untested |
| 26 | `PAY-IMPORT-0026` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0026] | Major | Untested |
| 27 | `PAY-IMPORT-0027` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0027] | Major | Untested |
| 28 | `PAY-IMPORT-0028` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0028] | Major | Untested |
| 29 | `PAY-IMPORT-0029` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=empty destination and no marker [PAY-IMPORT-0029] | Major | Untested |
| 30 | `PAY-IMPORT-0030` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0030] | Major | Untested |
| 31 | `PAY-IMPORT-0031` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0031] | Major | Untested |
| 32 | `PAY-IMPORT-0032` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0032] | Major | Untested |
| 33 | `PAY-IMPORT-0033` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=empty destination and no marker [PAY-IMPORT-0033] | Major | Untested |
| 34 | `PAY-IMPORT-0034` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0034] | Major | Untested |
| 35 | `PAY-IMPORT-0035` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0035] | Major | Untested |
| 36 | `PAY-IMPORT-0036` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0036] | Major | Untested |
| 37 | `PAY-IMPORT-0037` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=empty destination and no marker [PAY-IMPORT-0037] | Major | Untested |
| 38 | `PAY-IMPORT-0038` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0038] | Major | Untested |
| 39 | `PAY-IMPORT-0039` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0039] | Major | Untested |
| 40 | `PAY-IMPORT-0040` | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0040] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. PAY-IMPORT-0001 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=empty destination and no marker [PAY-IMPORT-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0001 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=empty destination and no marker [PAY-IMPORT-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=three valid source payment IDs; targetState=empty destination and no marker'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=three valid source payment IDs; destination=empty destination and no marker; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=three valid source payment IDs; targetState=empty destination and no marker]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=three valid source payment IDs; destination=empty destination and no marker; isolated source/target databases; case input: source=three valid source payment IDs; targetState=empty destination and no marker; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Import ordered source payments once; preserve user/amount/time/status, set LegacySourcePaymentId, placeholder last4/cardholder and commit marker atomically [Đối chiếu cho biến thể: isolated source/target databases — source=three valid source payment IDs; targetState=empty destination and no marker] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. PAY-IMPORT-0002 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0002 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=three valid source payment IDs; targetState=marker legacy-payment-import-v1 already exists'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=three valid source payment IDs; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=three valid source payment IDs; targetState=marker legacy-payment-import-v1 already exists]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=three valid source payment IDs; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases; case input: source=three valid source payment IDs; targetState=marker legacy-payment-import-v1 already exists; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Importer no-ops; does not import later rows after marker; no duplicate payment or second marker [Đối chiếu cho biến thể: isolated source/target databases — source=three valid source payment IDs; targetState=marker legacy-payment-import-v1 already exists] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. PAY-IMPORT-0003 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0003 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=three valid source payment IDs; targetState=SaveChanges failure inside transaction'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=three valid source payment IDs; destination=SaveChanges failure inside transaction; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=three valid source payment IDs; targetState=SaveChanges failure inside transaction]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=three valid source payment IDs; destination=SaveChanges failure inside transaction; isolated source/target databases; case input: source=three valid source payment IDs; targetState=SaveChanges failure inside transaction; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=three valid source payment IDs; targetState=SaveChanges failure inside transaction] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. PAY-IMPORT-0004 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0004 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=three valid source payment IDs; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=three valid source payment IDs; targetState=unique index conflict on LegacySourcePaymentId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=three valid source payment IDs; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=three valid source payment IDs; targetState=unique index conflict on LegacySourcePaymentId]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=three valid source payment IDs; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases; case input: source=three valid source payment IDs; targetState=unique index conflict on LegacySourcePaymentId; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=three valid source payment IDs; targetState=unique index conflict on LegacySourcePaymentId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. PAY-IMPORT-0005 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=empty destination and no marker [PAY-IMPORT-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0005 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=empty destination and no marker [PAY-IMPORT-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=empty destination and no marker'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=MONTHLY/YEARLY/ANNUAL plan aliases; destination=empty destination and no marker; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=empty destination and no marker]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=MONTHLY/YEARLY/ANNUAL plan aliases; destination=empty destination and no marker; isolated source/target databases; case input: source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=empty destination and no marker; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: ANNUAL normalizes to YEARLY; MONTHLY/YEARLY remain canonical; source payment IDs are preserved in LegacySourcePaymentId [Đối chiếu cho biến thể: isolated source/target databases — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=empty destination and no marker] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. PAY-IMPORT-0006 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0006 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=marker legacy-payment-import-v1 already exists'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=MONTHLY/YEARLY/ANNUAL plan aliases; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=marker legacy-payment-import-v1 already exists]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=MONTHLY/YEARLY/ANNUAL plan aliases; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases; case input: source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=marker legacy-payment-import-v1 already exists; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Importer no-ops; does not import later rows after marker; no duplicate payment or second marker [Đối chiếu cho biến thể: isolated source/target databases — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=marker legacy-payment-import-v1 already exists] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. PAY-IMPORT-0007 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0007 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=SaveChanges failure inside transaction'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=MONTHLY/YEARLY/ANNUAL plan aliases; destination=SaveChanges failure inside transaction; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=SaveChanges failure inside transaction]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=MONTHLY/YEARLY/ANNUAL plan aliases; destination=SaveChanges failure inside transaction; isolated source/target databases; case input: source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=SaveChanges failure inside transaction; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=SaveChanges failure inside transaction] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. PAY-IMPORT-0008 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0008 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=unique index conflict on LegacySourcePaymentId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=MONTHLY/YEARLY/ANNUAL plan aliases; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=unique index conflict on LegacySourcePaymentId]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=MONTHLY/YEARLY/ANNUAL plan aliases; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases; case input: source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=unique index conflict on LegacySourcePaymentId; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=MONTHLY/YEARLY/ANNUAL plan aliases; targetState=unique index conflict on LegacySourcePaymentId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. PAY-IMPORT-0009 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=empty destination and no marker [PAY-IMPORT-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0009 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=empty destination and no marker [PAY-IMPORT-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=SUCCESS/success/FAILED/PENDING statuses; targetState=empty destination and no marker'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=SUCCESS/success/FAILED/PENDING statuses; destination=empty destination and no marker; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=SUCCESS/success/FAILED/PENDING statuses; targetState=empty destination and no marker]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=SUCCESS/success/FAILED/PENDING statuses; destination=empty destination and no marker; isolated source/target databases; case input: source=SUCCESS/success/FAILED/PENDING statuses; targetState=empty destination and no marker; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: SUCCESS case-insensitively becomes COMPLETED; all other statuses are uppercased without mapping to success [Đối chiếu cho biến thể: isolated source/target databases — source=SUCCESS/success/FAILED/PENDING statuses; targetState=empty destination and no marker] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. PAY-IMPORT-0010 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0010 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=SUCCESS/success/FAILED/PENDING statuses; targetState=marker legacy-payment-import-v1 already exists'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=SUCCESS/success/FAILED/PENDING statuses; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=SUCCESS/success/FAILED/PENDING statuses; targetState=marker legacy-payment-import-v1 already exists]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=SUCCESS/success/FAILED/PENDING statuses; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases; case input: source=SUCCESS/success/FAILED/PENDING statuses; targetState=marker legacy-payment-import-v1 already exists; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Importer no-ops; does not import later rows after marker; no duplicate payment or second marker [Đối chiếu cho biến thể: isolated source/target databases — source=SUCCESS/success/FAILED/PENDING statuses; targetState=marker legacy-payment-import-v1 already exists] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. PAY-IMPORT-0011 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0011 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=SUCCESS/success/FAILED/PENDING statuses; targetState=SaveChanges failure inside transaction'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=SUCCESS/success/FAILED/PENDING statuses; destination=SaveChanges failure inside transaction; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=SUCCESS/success/FAILED/PENDING statuses; targetState=SaveChanges failure inside transaction]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=SUCCESS/success/FAILED/PENDING statuses; destination=SaveChanges failure inside transaction; isolated source/target databases; case input: source=SUCCESS/success/FAILED/PENDING statuses; targetState=SaveChanges failure inside transaction; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=SUCCESS/success/FAILED/PENDING statuses; targetState=SaveChanges failure inside transaction] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. PAY-IMPORT-0012 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0012 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=SUCCESS/success/FAILED/PENDING statuses; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=SUCCESS/success/FAILED/PENDING statuses; targetState=unique index conflict on LegacySourcePaymentId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=SUCCESS/success/FAILED/PENDING statuses; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=SUCCESS/success/FAILED/PENDING statuses; targetState=unique index conflict on LegacySourcePaymentId]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=SUCCESS/success/FAILED/PENDING statuses; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases; case input: source=SUCCESS/success/FAILED/PENDING statuses; targetState=unique index conflict on LegacySourcePaymentId; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=SUCCESS/success/FAILED/PENDING statuses; targetState=unique index conflict on LegacySourcePaymentId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. PAY-IMPORT-0013 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=empty destination and no marker [PAY-IMPORT-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0013 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=empty destination and no marker [PAY-IMPORT-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=UTC/Local/Unspecified PaymentDate; targetState=empty destination and no marker'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=UTC/Local/Unspecified PaymentDate; destination=empty destination and no marker; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=UTC/Local/Unspecified PaymentDate; targetState=empty destination and no marker]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=UTC/Local/Unspecified PaymentDate; destination=empty destination and no marker; isolated source/target databases; case input: source=UTC/Local/Unspecified PaymentDate; targetState=empty destination and no marker; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Local time converts to UTC; UTC remains UTC; Unspecified is treated as UTC by current NormalizeUtc helper [Đối chiếu cho biến thể: isolated source/target databases — source=UTC/Local/Unspecified PaymentDate; targetState=empty destination and no marker] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. PAY-IMPORT-0014 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0014 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=UTC/Local/Unspecified PaymentDate; targetState=marker legacy-payment-import-v1 already exists'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=UTC/Local/Unspecified PaymentDate; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=UTC/Local/Unspecified PaymentDate; targetState=marker legacy-payment-import-v1 already exists]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=UTC/Local/Unspecified PaymentDate; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases; case input: source=UTC/Local/Unspecified PaymentDate; targetState=marker legacy-payment-import-v1 already exists; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Importer no-ops; does not import later rows after marker; no duplicate payment or second marker [Đối chiếu cho biến thể: isolated source/target databases — source=UTC/Local/Unspecified PaymentDate; targetState=marker legacy-payment-import-v1 already exists] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. PAY-IMPORT-0015 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0015 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=UTC/Local/Unspecified PaymentDate; targetState=SaveChanges failure inside transaction'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=UTC/Local/Unspecified PaymentDate; destination=SaveChanges failure inside transaction; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=UTC/Local/Unspecified PaymentDate; targetState=SaveChanges failure inside transaction]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=UTC/Local/Unspecified PaymentDate; destination=SaveChanges failure inside transaction; isolated source/target databases; case input: source=UTC/Local/Unspecified PaymentDate; targetState=SaveChanges failure inside transaction; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=UTC/Local/Unspecified PaymentDate; targetState=SaveChanges failure inside transaction] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. PAY-IMPORT-0016 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0016 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=UTC/Local/Unspecified PaymentDate; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=UTC/Local/Unspecified PaymentDate; targetState=unique index conflict on LegacySourcePaymentId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=UTC/Local/Unspecified PaymentDate; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=UTC/Local/Unspecified PaymentDate; targetState=unique index conflict on LegacySourcePaymentId]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=UTC/Local/Unspecified PaymentDate; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases; case input: source=UTC/Local/Unspecified PaymentDate; targetState=unique index conflict on LegacySourcePaymentId; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=UTC/Local/Unspecified PaymentDate; targetState=unique index conflict on LegacySourcePaymentId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. PAY-IMPORT-0017 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=empty destination and no marker [PAY-IMPORT-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0017 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=empty destination and no marker [PAY-IMPORT-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=different UserId and amount values; targetState=empty destination and no marker'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=different UserId and amount values; destination=empty destination and no marker; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=different UserId and amount values; targetState=empty destination and no marker]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=different UserId and amount values; destination=empty destination and no marker; isolated source/target databases; case input: source=different UserId and amount values; targetState=empty destination and no marker; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Import ordered source payments once; preserve user/amount/time/status, set LegacySourcePaymentId, placeholder last4/cardholder and commit marker atomically [Đối chiếu cho biến thể: isolated source/target databases — source=different UserId and amount values; targetState=empty destination and no marker] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. PAY-IMPORT-0018 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0018 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=different UserId and amount values; targetState=marker legacy-payment-import-v1 already exists'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=different UserId and amount values; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=different UserId and amount values; targetState=marker legacy-payment-import-v1 already exists]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=different UserId and amount values; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases; case input: source=different UserId and amount values; targetState=marker legacy-payment-import-v1 already exists; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Importer no-ops; does not import later rows after marker; no duplicate payment or second marker [Đối chiếu cho biến thể: isolated source/target databases — source=different UserId and amount values; targetState=marker legacy-payment-import-v1 already exists] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. PAY-IMPORT-0019 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0019 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=different UserId and amount values; targetState=SaveChanges failure inside transaction'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=different UserId and amount values; destination=SaveChanges failure inside transaction; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=different UserId and amount values; targetState=SaveChanges failure inside transaction]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=different UserId and amount values; destination=SaveChanges failure inside transaction; isolated source/target databases; case input: source=different UserId and amount values; targetState=SaveChanges failure inside transaction; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=different UserId and amount values; targetState=SaveChanges failure inside transaction] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. PAY-IMPORT-0020 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0020 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=different UserId and amount values; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=different UserId and amount values; targetState=unique index conflict on LegacySourcePaymentId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=different UserId and amount values; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=different UserId and amount values; targetState=unique index conflict on LegacySourcePaymentId]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=different UserId and amount values; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases; case input: source=different UserId and amount values; targetState=unique index conflict on LegacySourcePaymentId; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=different UserId and amount values; targetState=unique index conflict on LegacySourcePaymentId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. PAY-IMPORT-0021 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=empty destination and no marker [PAY-IMPORT-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0021 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=empty destination and no marker [PAY-IMPORT-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=invalid plan value; targetState=empty destination and no marker'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=invalid plan value; destination=empty destination and no marker; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=invalid plan value; targetState=empty destination and no marker]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=invalid plan value; destination=empty destination and no marker; isolated source/target databases; case input: source=invalid plan value; targetState=empty destination and no marker; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Import fails for unsupported plan; marker does not commit; no silent plan substitution or partial rows [Đối chiếu cho biến thể: isolated source/target databases — source=invalid plan value; targetState=empty destination and no marker] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. PAY-IMPORT-0022 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0022 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=invalid plan value; targetState=marker legacy-payment-import-v1 already exists'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=invalid plan value; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=invalid plan value; targetState=marker legacy-payment-import-v1 already exists]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=invalid plan value; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases; case input: source=invalid plan value; targetState=marker legacy-payment-import-v1 already exists; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Importer no-ops; does not import later rows after marker; no duplicate payment or second marker [Đối chiếu cho biến thể: isolated source/target databases — source=invalid plan value; targetState=marker legacy-payment-import-v1 already exists] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. PAY-IMPORT-0023 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0023 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=invalid plan value; targetState=SaveChanges failure inside transaction'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=invalid plan value; destination=SaveChanges failure inside transaction; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=invalid plan value; targetState=SaveChanges failure inside transaction]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=invalid plan value; destination=SaveChanges failure inside transaction; isolated source/target databases; case input: source=invalid plan value; targetState=SaveChanges failure inside transaction; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=invalid plan value; targetState=SaveChanges failure inside transaction] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. PAY-IMPORT-0024 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0024 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=invalid plan value; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=invalid plan value; targetState=unique index conflict on LegacySourcePaymentId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=invalid plan value; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=invalid plan value; targetState=unique index conflict on LegacySourcePaymentId]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=invalid plan value; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases; case input: source=invalid plan value; targetState=unique index conflict on LegacySourcePaymentId; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=invalid plan value; targetState=unique index conflict on LegacySourcePaymentId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. PAY-IMPORT-0025 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=empty destination and no marker [PAY-IMPORT-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0025 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=empty destination and no marker [PAY-IMPORT-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=duplicate source ID already present without marker; targetState=empty destination and no marker'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=duplicate source ID already present without marker; destination=empty destination and no marker; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=duplicate source ID already present without marker; targetState=empty destination and no marker]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=duplicate source ID already present without marker; destination=empty destination and no marker; isolated source/target databases; case input: source=duplicate source ID already present without marker; targetState=empty destination and no marker; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Import ordered source payments once; preserve user/amount/time/status, set LegacySourcePaymentId, placeholder last4/cardholder and commit marker atomically [Đối chiếu cho biến thể: isolated source/target databases — source=duplicate source ID already present without marker; targetState=empty destination and no marker] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. PAY-IMPORT-0026 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0026 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=duplicate source ID already present without marker; targetState=marker legacy-payment-import-v1 already exists'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=duplicate source ID already present without marker; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=duplicate source ID already present without marker; targetState=marker legacy-payment-import-v1 already exists]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=duplicate source ID already present without marker; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases; case input: source=duplicate source ID already present without marker; targetState=marker legacy-payment-import-v1 already exists; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Importer no-ops; does not import later rows after marker; no duplicate payment or second marker [Đối chiếu cho biến thể: isolated source/target databases — source=duplicate source ID already present without marker; targetState=marker legacy-payment-import-v1 already exists] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. PAY-IMPORT-0027 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0027 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=duplicate source ID already present without marker; targetState=SaveChanges failure inside transaction'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=duplicate source ID already present without marker; destination=SaveChanges failure inside transaction; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=duplicate source ID already present without marker; targetState=SaveChanges failure inside transaction]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=duplicate source ID already present without marker; destination=SaveChanges failure inside transaction; isolated source/target databases; case input: source=duplicate source ID already present without marker; targetState=SaveChanges failure inside transaction; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=duplicate source ID already present without marker; targetState=SaveChanges failure inside transaction] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. PAY-IMPORT-0028 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0028 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=duplicate source ID already present without marker; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=duplicate source ID already present without marker; targetState=unique index conflict on LegacySourcePaymentId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=duplicate source ID already present without marker; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=duplicate source ID already present without marker; targetState=unique index conflict on LegacySourcePaymentId]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=duplicate source ID already present without marker; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases; case input: source=duplicate source ID already present without marker; targetState=unique index conflict on LegacySourcePaymentId; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=duplicate source ID already present without marker; targetState=unique index conflict on LegacySourcePaymentId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. PAY-IMPORT-0029 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=empty destination and no marker [PAY-IMPORT-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0029 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=empty destination and no marker [PAY-IMPORT-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=large ordered source batch; targetState=empty destination and no marker'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=large ordered source batch; destination=empty destination and no marker; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=large ordered source batch; targetState=empty destination and no marker]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=large ordered source batch; destination=empty destination and no marker; isolated source/target databases; case input: source=large ordered source batch; targetState=empty destination and no marker; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Import ordered source payments once; preserve user/amount/time/status, set LegacySourcePaymentId, placeholder last4/cardholder and commit marker atomically [Đối chiếu cho biến thể: isolated source/target databases — source=large ordered source batch; targetState=empty destination and no marker] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. PAY-IMPORT-0030 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0030 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=large ordered source batch; targetState=marker legacy-payment-import-v1 already exists'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=large ordered source batch; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=large ordered source batch; targetState=marker legacy-payment-import-v1 already exists]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=large ordered source batch; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases; case input: source=large ordered source batch; targetState=marker legacy-payment-import-v1 already exists; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Importer no-ops; does not import later rows after marker; no duplicate payment or second marker [Đối chiếu cho biến thể: isolated source/target databases — source=large ordered source batch; targetState=marker legacy-payment-import-v1 already exists] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. PAY-IMPORT-0031 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0031 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=large ordered source batch; targetState=SaveChanges failure inside transaction'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=large ordered source batch; destination=SaveChanges failure inside transaction; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=large ordered source batch; targetState=SaveChanges failure inside transaction]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=large ordered source batch; destination=SaveChanges failure inside transaction; isolated source/target databases; case input: source=large ordered source batch; targetState=SaveChanges failure inside transaction; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=large ordered source batch; targetState=SaveChanges failure inside transaction] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. PAY-IMPORT-0032 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0032 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=large ordered source batch; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=large ordered source batch; targetState=unique index conflict on LegacySourcePaymentId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=large ordered source batch; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=large ordered source batch; targetState=unique index conflict on LegacySourcePaymentId]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=large ordered source batch; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases; case input: source=large ordered source batch; targetState=unique index conflict on LegacySourcePaymentId; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=large ordered source batch; targetState=unique index conflict on LegacySourcePaymentId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. PAY-IMPORT-0033 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=empty destination and no marker [PAY-IMPORT-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0033 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=empty destination and no marker [PAY-IMPORT-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=source table empty; targetState=empty destination and no marker'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=source table empty; destination=empty destination and no marker; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=source table empty; targetState=empty destination and no marker]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=source table empty; destination=empty destination and no marker; isolated source/target databases; case input: source=source table empty; targetState=empty destination and no marker; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No PaymentRecord imported; migration marker is still committed once to prevent repeated empty scans [Đối chiếu cho biến thể: isolated source/target databases — source=source table empty; targetState=empty destination and no marker] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. PAY-IMPORT-0034 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0034 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=source table empty; targetState=marker legacy-payment-import-v1 already exists'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=source table empty; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=source table empty; targetState=marker legacy-payment-import-v1 already exists]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=source table empty; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases; case input: source=source table empty; targetState=marker legacy-payment-import-v1 already exists; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Importer no-ops; does not import later rows after marker; no duplicate payment or second marker [Đối chiếu cho biến thể: isolated source/target databases — source=source table empty; targetState=marker legacy-payment-import-v1 already exists] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. PAY-IMPORT-0035 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0035 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=source table empty; targetState=SaveChanges failure inside transaction'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=source table empty; destination=SaveChanges failure inside transaction; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=source table empty; targetState=SaveChanges failure inside transaction]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=source table empty; destination=SaveChanges failure inside transaction; isolated source/target databases; case input: source=source table empty; targetState=SaveChanges failure inside transaction; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=source table empty; targetState=SaveChanges failure inside transaction] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. PAY-IMPORT-0036 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0036 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=source table empty; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=source table empty; targetState=unique index conflict on LegacySourcePaymentId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=source table empty; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=source table empty; targetState=unique index conflict on LegacySourcePaymentId]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=source table empty; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases; case input: source=source table empty; targetState=unique index conflict on LegacySourcePaymentId; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=source table empty; targetState=unique index conflict on LegacySourcePaymentId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. PAY-IMPORT-0037 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=empty destination and no marker [PAY-IMPORT-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0037 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=empty destination and no marker [PAY-IMPORT-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=legacy rows with sensitive sentinel values in unrelated columns; targetState=empty destination and no marker'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=legacy rows with sensitive sentinel values in unrelated columns; destination=empty destination and no marker; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=empty destination and no marker]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=legacy rows with sensitive sentinel values in unrelated columns; destination=empty destination and no marker; isolated source/target databases; case input: source=legacy rows with sensitive sentinel values in unrelated columns; targetState=empty destination and no marker; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Legacy entity contains no PAN/CVV fields; imported card last4 uses documented placeholder 4242 and holder label Member Cardholder [Đối chiếu cho biến thể: isolated source/target databases — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=empty destination and no marker] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. PAY-IMPORT-0038 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0038 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=marker legacy-payment-import-v1 already exists [PAY-IMPORT-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=legacy rows with sensitive sentinel values in unrelated columns; targetState=marker legacy-payment-import-v1 already exists'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=legacy rows with sensitive sentinel values in unrelated columns; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=marker legacy-payment-import-v1 already exists]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=legacy rows with sensitive sentinel values in unrelated columns; destination=marker legacy-payment-import-v1 already exists; isolated source/target databases; case input: source=legacy rows with sensitive sentinel values in unrelated columns; targetState=marker legacy-payment-import-v1 already exists; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Importer no-ops; does not import later rows after marker; no duplicate payment or second marker [Đối chiếu cho biến thể: isolated source/target databases — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=marker legacy-payment-import-v1 already exists] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. PAY-IMPORT-0039 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0039 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=SaveChanges failure inside transaction [PAY-IMPORT-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=legacy rows with sensitive sentinel values in unrelated columns; targetState=SaveChanges failure inside transaction'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=legacy rows with sensitive sentinel values in unrelated columns; destination=SaveChanges failure inside transaction; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=SaveChanges failure inside transaction]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=legacy rows with sensitive sentinel values in unrelated columns; destination=SaveChanges failure inside transaction; isolated source/target databases; case input: source=legacy rows with sensitive sentinel values in unrelated columns; targetState=SaveChanges failure inside transaction; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=SaveChanges failure inside transaction] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. PAY-IMPORT-0040 — Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | PAY-IMPORT-0040 |
| 3 | **Tên kiểm thử** | Di trú dữ liệu lịch sử Legacy Payment [isolated source/target databases] — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=unique index conflict on LegacySourcePaymentId [PAY-IMPORT-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Legacy payment import' khi 'Legacy data shape × destination state' bằng dữ liệu 'source=legacy rows with sensitive sentinel values in unrelated columns; targetState=unique index conflict on LegacySourcePaymentId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Legacy SQL fixture=legacy rows with sensitive sentinel values in unrelated columns; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Tạo legacy source rows và migration marker đúng case; dùng SQL Server để kiểm tra transaction/unique constraint. 3) Thực hiện chính xác: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: isolated source/target databases — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=unique index conflict on LegacySourcePaymentId]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Legacy SQL fixture=legacy rows with sensitive sentinel values in unrelated columns; destination=unique index conflict on LegacySourcePaymentId; isolated source/target databases; case input: source=legacy rows with sensitive sentinel values in unrelated columns; targetState=unique index conflict on LegacySourcePaymentId; request data/action: Call ImportLegacyDataAsync; compare source and target rows, normalized fields, marker and rollback behavior |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu imported IDs/fields, marker, transaction rollback và unique key behavior. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction rolls back imported rows and migration marker; failure is visible and a clean retry remains possible [Đối chiếu cho biến thể: isolated source/target databases — source=legacy rows with sensitive sentinel values in unrelated columns; targetState=unique index conflict on LegacySourcePaymentId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program startup import; PaymentApplicationService.ImportLegacyDataAsync/NormalizePlan/NormalizeStatus/NormalizeUtc; PaymentDbContext indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
