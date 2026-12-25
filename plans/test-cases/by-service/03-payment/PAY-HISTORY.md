# PAY-HISTORY — Lịch sử thanh toán

- **Service / Thư mục:** `03-payment` — Payment
- **Mã nguồn đối chiếu:** `services/payment/`
- **Tổng số test case:** **60** (`Critical`: 0 · `Major`: 60 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `PAY-HISTORY-0001` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=anonymous GET /api/payments/me [PAY-HISTORY-0001] | Major | Untested |
| 2 | `PAY-HISTORY-0002` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=Guest GET /api/payments/me [PAY-HISTORY-0002] | Major | Untested |
| 3 | `PAY-HISTORY-0003` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=Member M1 GET own history [PAY-HISTORY-0003] | Major | Untested |
| 4 | `PAY-HISTORY-0004` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=Member M2 GET own history [PAY-HISTORY-0004] | Major | Untested |
| 5 | `PAY-HISTORY-0005` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments; fixture=empty table; principal=Member M1 GET Admin all route [PAY-HISTORY-0005] | Major | Untested |
| 6 | `PAY-HISTORY-0006` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments; fixture=empty table; principal=Admin A1 GET all history [PAY-HISTORY-0006] | Major | Untested |
| 7 | `PAY-HISTORY-0007` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=anonymous GET /api/payments/me [PAY-HISTORY-0007] | Major | Untested |
| 8 | `PAY-HISTORY-0008` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=Guest GET /api/payments/me [PAY-HISTORY-0008] | Major | Untested |
| 9 | `PAY-HISTORY-0009` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=Member M1 GET own history [PAY-HISTORY-0009] | Major | Untested |
| 10 | `PAY-HISTORY-0010` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=Member M2 GET own history [PAY-HISTORY-0010] | Major | Untested |
| 11 | `PAY-HISTORY-0011` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments; fixture=one M1 payment; principal=Member M1 GET Admin all route [PAY-HISTORY-0011] | Major | Untested |
| 12 | `PAY-HISTORY-0012` | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments; fixture=one M1 payment; principal=Admin A1 GET all history [PAY-HISTORY-0012] | Major | Untested |
| 13 | `PAY-HISTORY-0013` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=anonymous GET /api/payments/me [PAY-HISTORY-0013] | Major | Untested |
| 14 | `PAY-HISTORY-0014` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Guest GET /api/payments/me [PAY-HISTORY-0014] | Major | Untested |
| 15 | `PAY-HISTORY-0015` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M1 GET own history [PAY-HISTORY-0015] | Major | Untested |
| 16 | `PAY-HISTORY-0016` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M2 GET own history [PAY-HISTORY-0016] | Major | Untested |
| 17 | `PAY-HISTORY-0017` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Member M1 GET Admin all route [PAY-HISTORY-0017] | Major | Untested |
| 18 | `PAY-HISTORY-0018` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Admin A1 GET all history [PAY-HISTORY-0018] | Major | Untested |
| 19 | `PAY-HISTORY-0019` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=anonymous GET /api/payments/me [PAY-HISTORY-0019] | Major | Untested |
| 20 | `PAY-HISTORY-0020` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=Guest GET /api/payments/me [PAY-HISTORY-0020] | Major | Untested |
| 21 | `PAY-HISTORY-0021` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=Member M1 GET own history [PAY-HISTORY-0021] | Major | Untested |
| 22 | `PAY-HISTORY-0022` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=Member M2 GET own history [PAY-HISTORY-0022] | Major | Untested |
| 23 | `PAY-HISTORY-0023` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=only M2 has rows; principal=Member M1 GET Admin all route [PAY-HISTORY-0023] | Major | Untested |
| 24 | `PAY-HISTORY-0024` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=only M2 has rows; principal=Admin A1 GET all history [PAY-HISTORY-0024] | Major | Untested |
| 25 | `PAY-HISTORY-0025` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=anonymous GET /api/payments/me [PAY-HISTORY-0025] | Major | Untested |
| 26 | `PAY-HISTORY-0026` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Guest GET /api/payments/me [PAY-HISTORY-0026] | Major | Untested |
| 27 | `PAY-HISTORY-0027` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET own history [PAY-HISTORY-0027] | Major | Untested |
| 28 | `PAY-HISTORY-0028` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M2 GET own history [PAY-HISTORY-0028] | Major | Untested |
| 29 | `PAY-HISTORY-0029` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET Admin all route [PAY-HISTORY-0029] | Major | Untested |
| 30 | `PAY-HISTORY-0030` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Admin A1 GET all history [PAY-HISTORY-0030] | Major | Untested |
| 31 | `PAY-HISTORY-0031` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=anonymous GET /api/payments/me [PAY-HISTORY-0031] | Major | Untested |
| 32 | `PAY-HISTORY-0032` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Guest GET /api/payments/me [PAY-HISTORY-0032] | Major | Untested |
| 33 | `PAY-HISTORY-0033` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET own history [PAY-HISTORY-0033] | Major | Untested |
| 34 | `PAY-HISTORY-0034` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M2 GET own history [PAY-HISTORY-0034] | Major | Untested |
| 35 | `PAY-HISTORY-0035` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET Admin all route [PAY-HISTORY-0035] | Major | Untested |
| 36 | `PAY-HISTORY-0036` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Admin A1 GET all history [PAY-HISTORY-0036] | Major | Untested |
| 37 | `PAY-HISTORY-0037` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=anonymous GET /api/payments/me [PAY-HISTORY-0037] | Major | Untested |
| 38 | `PAY-HISTORY-0038` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Guest GET /api/payments/me [PAY-HISTORY-0038] | Major | Untested |
| 39 | `PAY-HISTORY-0039` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M1 GET own history [PAY-HISTORY-0039] | Major | Untested |
| 40 | `PAY-HISTORY-0040` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M2 GET own history [PAY-HISTORY-0040] | Major | Untested |
| 41 | `PAY-HISTORY-0041` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=10,000 rows with latest boundary; principal=Member M1 GET Admin all route [PAY-HISTORY-0041] | Major | Untested |
| 42 | `PAY-HISTORY-0042` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=10,000 rows with latest boundary; principal=Admin A1 GET all history [PAY-HISTORY-0042] | Major | Untested |
| 43 | `PAY-HISTORY-0043` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=anonymous GET /api/payments/me [PAY-HISTORY-0043] | Major | Untested |
| 44 | `PAY-HISTORY-0044` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Guest GET /api/payments/me [PAY-HISTORY-0044] | Major | Untested |
| 45 | `PAY-HISTORY-0045` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M1 GET own history [PAY-HISTORY-0045] | Major | Untested |
| 46 | `PAY-HISTORY-0046` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M2 GET own history [PAY-HISTORY-0046] | Major | Untested |
| 47 | `PAY-HISTORY-0047` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Member M1 GET Admin all route [PAY-HISTORY-0047] | Major | Untested |
| 48 | `PAY-HISTORY-0048` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Admin A1 GET all history [PAY-HISTORY-0048] | Major | Untested |
| 49 | `PAY-HISTORY-0049` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=anonymous GET /api/payments/me [PAY-HISTORY-0049] | Major | Untested |
| 50 | `PAY-HISTORY-0050` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Guest GET /api/payments/me [PAY-HISTORY-0050] | Major | Untested |
| 51 | `PAY-HISTORY-0051` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET own history [PAY-HISTORY-0051] | Major | Untested |
| 52 | `PAY-HISTORY-0052` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M2 GET own history [PAY-HISTORY-0052] | Major | Untested |
| 53 | `PAY-HISTORY-0053` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET Admin all route [PAY-HISTORY-0053] | Major | Untested |
| 54 | `PAY-HISTORY-0054` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Admin A1 GET all history [PAY-HISTORY-0054] | Major | Untested |
| 55 | `PAY-HISTORY-0055` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=anonymous GET /api/payments/me [PAY-HISTORY-0055] | Major | Untested |
| 56 | `PAY-HISTORY-0056` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Guest GET /api/payments/me [PAY-HISTORY-0056] | Major | Untested |
| 57 | `PAY-HISTORY-0057` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M1 GET own history [PAY-HISTORY-0057] | Major | Untested |
| 58 | `PAY-HISTORY-0058` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M2 GET own history [PAY-HISTORY-0058] | Major | Untested |
| 59 | `PAY-HISTORY-0059` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Member M1 GET Admin all route [PAY-HISTORY-0059] | Major | Untested |
| 60 | `PAY-HISTORY-0060` | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Admin A1 GET all history [PAY-HISTORY-0060] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. PAY-HISTORY-0001 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=anonymous GET /api/payments/me [PAY-HISTORY-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0001 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=anonymous GET /api/payments/me [PAY-HISTORY-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=empty table; principal=anonymous GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=empty table; principal/view=anonymous GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=empty table — GET /api/payments/me; fixture=empty table; principal=anonymous GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=empty table; principal/view=anonymous GET /api/payments/me; case input: GET /api/payments/me; fixture=empty table; principal=anonymous GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment result data [Đối chiếu cho biến thể: Dataset=empty table — GET /api/payments/me; fixture=empty table; principal=anonymous GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. PAY-HISTORY-0002 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=Guest GET /api/payments/me [PAY-HISTORY-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0002 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=Guest GET /api/payments/me [PAY-HISTORY-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=empty table; principal=Guest GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=empty table; principal/view=Guest GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=empty table — GET /api/payments/me; fixture=empty table; principal=Guest GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=empty table; principal/view=Guest GET /api/payments/me; case input: GET /api/payments/me; fixture=empty table; principal=Guest GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: Dataset=empty table — GET /api/payments/me; fixture=empty table; principal=Guest GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. PAY-HISTORY-0003 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=Member M1 GET own history [PAY-HISTORY-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0003 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=Member M1 GET own history [PAY-HISTORY-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=empty table; principal=Member M1 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=empty table; principal/view=Member M1 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=empty table — GET /api/payments/me; fixture=empty table; principal=Member M1 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=empty table; principal/view=Member M1 GET own history; case input: GET /api/payments/me; fixture=empty table; principal=Member M1 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; UserId comes only from NameIdentifier; only M1 rows ordered PaymentDateUtc descending; DTO allowlist enforced [Đối chiếu cho biến thể: Dataset=empty table — GET /api/payments/me; fixture=empty table; principal=Member M1 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. PAY-HISTORY-0004 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=Member M2 GET own history [PAY-HISTORY-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0004 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments/me; fixture=empty table; principal=Member M2 GET own history [PAY-HISTORY-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=empty table; principal=Member M2 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=empty table; principal/view=Member M2 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=empty table — GET /api/payments/me; fixture=empty table; principal=Member M2 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=empty table; principal/view=Member M2 GET own history; case input: GET /api/payments/me; fixture=empty table; principal=Member M2 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only M2 rows; M1 IDs and counts are absent; order newest first [Đối chiếu cho biến thể: Dataset=empty table — GET /api/payments/me; fixture=empty table; principal=Member M2 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. PAY-HISTORY-0005 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments; fixture=empty table; principal=Member M1 GET Admin all route [PAY-HISTORY-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0005 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments; fixture=empty table; principal=Member M1 GET Admin all route [PAY-HISTORY-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=empty table; principal=Member M1 GET Admin all route'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=empty table; principal/view=Member M1 GET Admin all route |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=empty table — GET /api/payments; fixture=empty table; principal=Member M1 GET Admin all route]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=empty table; principal/view=Member M1 GET Admin all route; case input: GET /api/payments; fixture=empty table; principal=Member M1 GET Admin all route; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: Dataset=empty table — GET /api/payments; fixture=empty table; principal=Member M1 GET Admin all route] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. PAY-HISTORY-0006 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments; fixture=empty table; principal=Admin A1 GET all history [PAY-HISTORY-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0006 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=empty table] — GET /api/payments; fixture=empty table; principal=Admin A1 GET all history [PAY-HISTORY-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=empty table; principal=Admin A1 GET all history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=empty table; principal/view=Admin A1 GET all history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=empty table — GET /api/payments; fixture=empty table; principal=Admin A1 GET all history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=empty table; principal/view=Admin A1 GET all history; case input: GET /api/payments; fixture=empty table; principal=Admin A1 GET all history; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; all authorized rows ordered newest first; response contains only PaymentId, PlanType, Amount, PaymentDateUtc and Status; Admin list is currently unpaged [Đối chiếu cho biến thể: Dataset=empty table — GET /api/payments; fixture=empty table; principal=Admin A1 GET all history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. PAY-HISTORY-0007 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=anonymous GET /api/payments/me [PAY-HISTORY-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0007 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=anonymous GET /api/payments/me [PAY-HISTORY-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=one M1 payment; principal=anonymous GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=one M1 payment; principal/view=anonymous GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=one M1 payment — GET /api/payments/me; fixture=one M1 payment; principal=anonymous GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=one M1 payment; principal/view=anonymous GET /api/payments/me; case input: GET /api/payments/me; fixture=one M1 payment; principal=anonymous GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment result data [Đối chiếu cho biến thể: Dataset=one M1 payment — GET /api/payments/me; fixture=one M1 payment; principal=anonymous GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. PAY-HISTORY-0008 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=Guest GET /api/payments/me [PAY-HISTORY-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0008 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=Guest GET /api/payments/me [PAY-HISTORY-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=one M1 payment; principal=Guest GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=one M1 payment; principal/view=Guest GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=one M1 payment — GET /api/payments/me; fixture=one M1 payment; principal=Guest GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=one M1 payment; principal/view=Guest GET /api/payments/me; case input: GET /api/payments/me; fixture=one M1 payment; principal=Guest GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: Dataset=one M1 payment — GET /api/payments/me; fixture=one M1 payment; principal=Guest GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. PAY-HISTORY-0009 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=Member M1 GET own history [PAY-HISTORY-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0009 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=Member M1 GET own history [PAY-HISTORY-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=one M1 payment; principal=Member M1 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=one M1 payment; principal/view=Member M1 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=one M1 payment — GET /api/payments/me; fixture=one M1 payment; principal=Member M1 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=one M1 payment; principal/view=Member M1 GET own history; case input: GET /api/payments/me; fixture=one M1 payment; principal=Member M1 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; UserId comes only from NameIdentifier; only M1 rows ordered PaymentDateUtc descending; DTO allowlist enforced [Đối chiếu cho biến thể: Dataset=one M1 payment — GET /api/payments/me; fixture=one M1 payment; principal=Member M1 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. PAY-HISTORY-0010 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=Member M2 GET own history [PAY-HISTORY-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0010 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments/me; fixture=one M1 payment; principal=Member M2 GET own history [PAY-HISTORY-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=one M1 payment; principal=Member M2 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=one M1 payment; principal/view=Member M2 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=one M1 payment — GET /api/payments/me; fixture=one M1 payment; principal=Member M2 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=one M1 payment; principal/view=Member M2 GET own history; case input: GET /api/payments/me; fixture=one M1 payment; principal=Member M2 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only M2 rows; M1 IDs and counts are absent; order newest first [Đối chiếu cho biến thể: Dataset=one M1 payment — GET /api/payments/me; fixture=one M1 payment; principal=Member M2 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. PAY-HISTORY-0011 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments; fixture=one M1 payment; principal=Member M1 GET Admin all route [PAY-HISTORY-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0011 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments; fixture=one M1 payment; principal=Member M1 GET Admin all route [PAY-HISTORY-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=one M1 payment; principal=Member M1 GET Admin all route'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=one M1 payment; principal/view=Member M1 GET Admin all route |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=one M1 payment — GET /api/payments; fixture=one M1 payment; principal=Member M1 GET Admin all route]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=one M1 payment; principal/view=Member M1 GET Admin all route; case input: GET /api/payments; fixture=one M1 payment; principal=Member M1 GET Admin all route; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: Dataset=one M1 payment — GET /api/payments; fixture=one M1 payment; principal=Member M1 GET Admin all route] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. PAY-HISTORY-0012 — Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments; fixture=one M1 payment; principal=Admin A1 GET all history [PAY-HISTORY-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0012 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment [Dataset=one M1 payment] — GET /api/payments; fixture=one M1 payment; principal=Admin A1 GET all history [PAY-HISTORY-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=one M1 payment; principal=Admin A1 GET all history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=one M1 payment; principal/view=Admin A1 GET all history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Dataset=one M1 payment — GET /api/payments; fixture=one M1 payment; principal=Admin A1 GET all history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=one M1 payment; principal/view=Admin A1 GET all history; case input: GET /api/payments; fixture=one M1 payment; principal=Admin A1 GET all history; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; all authorized rows ordered newest first; response contains only PaymentId, PlanType, Amount, PaymentDateUtc and Status; Admin list is currently unpaged [Đối chiếu cho biến thể: Dataset=one M1 payment — GET /api/payments; fixture=one M1 payment; principal=Admin A1 GET all history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. PAY-HISTORY-0013 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=anonymous GET /api/payments/me [PAY-HISTORY-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0013 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=anonymous GET /api/payments/me [PAY-HISTORY-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=anonymous GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=M1 and M2 interleaved payments; principal/view=anonymous GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=anonymous GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=M1 and M2 interleaved payments; principal/view=anonymous GET /api/payments/me; case input: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=anonymous GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=anonymous GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. PAY-HISTORY-0014 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Guest GET /api/payments/me [PAY-HISTORY-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0014 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Guest GET /api/payments/me [PAY-HISTORY-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Guest GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=M1 and M2 interleaved payments; principal/view=Guest GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Guest GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=M1 and M2 interleaved payments; principal/view=Guest GET /api/payments/me; case input: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Guest GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Guest GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. PAY-HISTORY-0015 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M1 GET own history [PAY-HISTORY-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0015 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M1 GET own history [PAY-HISTORY-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M1 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=M1 and M2 interleaved payments; principal/view=Member M1 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M1 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=M1 and M2 interleaved payments; principal/view=Member M1 GET own history; case input: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M1 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; UserId comes only from NameIdentifier; only M1 rows ordered PaymentDateUtc descending; DTO allowlist enforced [Đối chiếu cho biến thể: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M1 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. PAY-HISTORY-0016 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M2 GET own history [PAY-HISTORY-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0016 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M2 GET own history [PAY-HISTORY-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M2 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=M1 and M2 interleaved payments; principal/view=Member M2 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M2 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=M1 and M2 interleaved payments; principal/view=Member M2 GET own history; case input: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M2 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only M2 rows; M1 IDs and counts are absent; order newest first [Đối chiếu cho biến thể: GET /api/payments/me; fixture=M1 and M2 interleaved payments; principal=Member M2 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. PAY-HISTORY-0017 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Member M1 GET Admin all route [PAY-HISTORY-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0017 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Member M1 GET Admin all route [PAY-HISTORY-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Member M1 GET Admin all route'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=M1 and M2 interleaved payments; principal/view=Member M1 GET Admin all route |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Member M1 GET Admin all route]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=M1 and M2 interleaved payments; principal/view=Member M1 GET Admin all route; case input: GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Member M1 GET Admin all route; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Member M1 GET Admin all route] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. PAY-HISTORY-0018 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Admin A1 GET all history [PAY-HISTORY-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0018 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Admin A1 GET all history [PAY-HISTORY-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Admin A1 GET all history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=M1 and M2 interleaved payments; principal/view=Admin A1 GET all history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Admin A1 GET all history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=M1 and M2 interleaved payments; principal/view=Admin A1 GET all history; case input: GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Admin A1 GET all history; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; all authorized rows ordered newest first; response contains only PaymentId, PlanType, Amount, PaymentDateUtc and Status; Admin list is currently unpaged [Đối chiếu cho biến thể: GET /api/payments; fixture=M1 and M2 interleaved payments; principal=Admin A1 GET all history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. PAY-HISTORY-0019 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=anonymous GET /api/payments/me [PAY-HISTORY-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0019 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=anonymous GET /api/payments/me [PAY-HISTORY-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=only M2 has rows; principal=anonymous GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=only M2 has rows; principal/view=anonymous GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=only M2 has rows; principal=anonymous GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=only M2 has rows; principal/view=anonymous GET /api/payments/me; case input: GET /api/payments/me; fixture=only M2 has rows; principal=anonymous GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=only M2 has rows; principal=anonymous GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. PAY-HISTORY-0020 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=Guest GET /api/payments/me [PAY-HISTORY-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0020 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=Guest GET /api/payments/me [PAY-HISTORY-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=only M2 has rows; principal=Guest GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=only M2 has rows; principal/view=Guest GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=only M2 has rows; principal=Guest GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=only M2 has rows; principal/view=Guest GET /api/payments/me; case input: GET /api/payments/me; fixture=only M2 has rows; principal=Guest GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=only M2 has rows; principal=Guest GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. PAY-HISTORY-0021 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=Member M1 GET own history [PAY-HISTORY-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0021 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=Member M1 GET own history [PAY-HISTORY-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=only M2 has rows; principal=Member M1 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=only M2 has rows; principal/view=Member M1 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=only M2 has rows; principal=Member M1 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=only M2 has rows; principal/view=Member M1 GET own history; case input: GET /api/payments/me; fixture=only M2 has rows; principal=Member M1 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; UserId comes only from NameIdentifier; only M1 rows ordered PaymentDateUtc descending; DTO allowlist enforced [Đối chiếu cho biến thể: GET /api/payments/me; fixture=only M2 has rows; principal=Member M1 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. PAY-HISTORY-0022 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=Member M2 GET own history [PAY-HISTORY-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0022 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=only M2 has rows; principal=Member M2 GET own history [PAY-HISTORY-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=only M2 has rows; principal=Member M2 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=only M2 has rows; principal/view=Member M2 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=only M2 has rows; principal=Member M2 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=only M2 has rows; principal/view=Member M2 GET own history; case input: GET /api/payments/me; fixture=only M2 has rows; principal=Member M2 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only M2 rows; M1 IDs and counts are absent; order newest first [Đối chiếu cho biến thể: GET /api/payments/me; fixture=only M2 has rows; principal=Member M2 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. PAY-HISTORY-0023 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=only M2 has rows; principal=Member M1 GET Admin all route [PAY-HISTORY-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0023 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=only M2 has rows; principal=Member M1 GET Admin all route [PAY-HISTORY-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=only M2 has rows; principal=Member M1 GET Admin all route'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=only M2 has rows; principal/view=Member M1 GET Admin all route |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=only M2 has rows; principal=Member M1 GET Admin all route]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=only M2 has rows; principal/view=Member M1 GET Admin all route; case input: GET /api/payments; fixture=only M2 has rows; principal=Member M1 GET Admin all route; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments; fixture=only M2 has rows; principal=Member M1 GET Admin all route] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. PAY-HISTORY-0024 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=only M2 has rows; principal=Admin A1 GET all history [PAY-HISTORY-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0024 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=only M2 has rows; principal=Admin A1 GET all history [PAY-HISTORY-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=only M2 has rows; principal=Admin A1 GET all history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=only M2 has rows; principal/view=Admin A1 GET all history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=only M2 has rows; principal=Admin A1 GET all history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=only M2 has rows; principal/view=Admin A1 GET all history; case input: GET /api/payments; fixture=only M2 has rows; principal=Admin A1 GET all history; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; all authorized rows ordered newest first; response contains only PaymentId, PlanType, Amount, PaymentDateUtc and Status; Admin list is currently unpaged [Đối chiếu cho biến thể: GET /api/payments; fixture=only M2 has rows; principal=Admin A1 GET all history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. PAY-HISTORY-0025 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=anonymous GET /api/payments/me [PAY-HISTORY-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0025 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=anonymous GET /api/payments/me [PAY-HISTORY-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=anonymous GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=anonymous GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=anonymous GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=anonymous GET /api/payments/me; case input: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=anonymous GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=anonymous GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. PAY-HISTORY-0026 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Guest GET /api/payments/me [PAY-HISTORY-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0026 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Guest GET /api/payments/me [PAY-HISTORY-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Guest GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=Guest GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Guest GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=Guest GET /api/payments/me; case input: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Guest GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Guest GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. PAY-HISTORY-0027 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET own history [PAY-HISTORY-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0027 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET own history [PAY-HISTORY-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=Member M1 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=Member M1 GET own history; case input: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; UserId comes only from NameIdentifier; only M1 rows ordered PaymentDateUtc descending; DTO allowlist enforced [Đối chiếu cho biến thể: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. PAY-HISTORY-0028 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M2 GET own history [PAY-HISTORY-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0028 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M2 GET own history [PAY-HISTORY-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M2 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=Member M2 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M2 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=Member M2 GET own history; case input: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M2 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only M2 rows; M1 IDs and counts are absent; order newest first [Đối chiếu cho biến thể: GET /api/payments/me; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M2 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. PAY-HISTORY-0029 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET Admin all route [PAY-HISTORY-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0029 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET Admin all route [PAY-HISTORY-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET Admin all route'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=Member M1 GET Admin all route |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET Admin all route]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=Member M1 GET Admin all route; case input: GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET Admin all route; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Member M1 GET Admin all route] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. PAY-HISTORY-0030 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Admin A1 GET all history [PAY-HISTORY-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0030 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Admin A1 GET all history [PAY-HISTORY-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Admin A1 GET all history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=Admin A1 GET all history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Admin A1 GET all history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=mixed COMPLETED/FAILED/PENDING statuses; principal/view=Admin A1 GET all history; case input: GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Admin A1 GET all history; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; all authorized rows ordered newest first; response contains only PaymentId, PlanType, Amount, PaymentDateUtc and Status; Admin list is currently unpaged [Đối chiếu cho biến thể: GET /api/payments; fixture=mixed COMPLETED/FAILED/PENDING statuses; principal=Admin A1 GET all history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. PAY-HISTORY-0031 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=anonymous GET /api/payments/me [PAY-HISTORY-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0031 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=anonymous GET /api/payments/me [PAY-HISTORY-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=anonymous GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=equal PaymentDateUtc timestamps; principal/view=anonymous GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=anonymous GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=equal PaymentDateUtc timestamps; principal/view=anonymous GET /api/payments/me; case input: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=anonymous GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=anonymous GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. PAY-HISTORY-0032 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Guest GET /api/payments/me [PAY-HISTORY-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0032 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Guest GET /api/payments/me [PAY-HISTORY-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Guest GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=equal PaymentDateUtc timestamps; principal/view=Guest GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Guest GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=equal PaymentDateUtc timestamps; principal/view=Guest GET /api/payments/me; case input: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Guest GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Guest GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. PAY-HISTORY-0033 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET own history [PAY-HISTORY-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0033 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET own history [PAY-HISTORY-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=equal PaymentDateUtc timestamps; principal/view=Member M1 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=equal PaymentDateUtc timestamps; principal/view=Member M1 GET own history; case input: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; UserId comes only from NameIdentifier; only M1 rows ordered PaymentDateUtc descending; DTO allowlist enforced [Đối chiếu cho biến thể: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. PAY-HISTORY-0034 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M2 GET own history [PAY-HISTORY-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0034 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M2 GET own history [PAY-HISTORY-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M2 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=equal PaymentDateUtc timestamps; principal/view=Member M2 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M2 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=equal PaymentDateUtc timestamps; principal/view=Member M2 GET own history; case input: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M2 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only M2 rows; M1 IDs and counts are absent; order newest first [Đối chiếu cho biến thể: GET /api/payments/me; fixture=equal PaymentDateUtc timestamps; principal=Member M2 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. PAY-HISTORY-0035 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET Admin all route [PAY-HISTORY-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0035 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET Admin all route [PAY-HISTORY-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET Admin all route'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=equal PaymentDateUtc timestamps; principal/view=Member M1 GET Admin all route |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET Admin all route]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=equal PaymentDateUtc timestamps; principal/view=Member M1 GET Admin all route; case input: GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET Admin all route; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Member M1 GET Admin all route] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. PAY-HISTORY-0036 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Admin A1 GET all history [PAY-HISTORY-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0036 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Admin A1 GET all history [PAY-HISTORY-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Admin A1 GET all history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=equal PaymentDateUtc timestamps; principal/view=Admin A1 GET all history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Admin A1 GET all history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=equal PaymentDateUtc timestamps; principal/view=Admin A1 GET all history; case input: GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Admin A1 GET all history; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; all authorized rows ordered newest first; response contains only PaymentId, PlanType, Amount, PaymentDateUtc and Status; Admin list is currently unpaged [Đối chiếu cho biến thể: GET /api/payments; fixture=equal PaymentDateUtc timestamps; principal=Admin A1 GET all history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. PAY-HISTORY-0037 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=anonymous GET /api/payments/me [PAY-HISTORY-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0037 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=anonymous GET /api/payments/me [PAY-HISTORY-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=anonymous GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=10,000 rows with latest boundary; principal/view=anonymous GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=anonymous GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=10,000 rows with latest boundary; principal/view=anonymous GET /api/payments/me; case input: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=anonymous GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=anonymous GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. PAY-HISTORY-0038 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Guest GET /api/payments/me [PAY-HISTORY-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0038 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Guest GET /api/payments/me [PAY-HISTORY-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Guest GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=10,000 rows with latest boundary; principal/view=Guest GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Guest GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=10,000 rows with latest boundary; principal/view=Guest GET /api/payments/me; case input: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Guest GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Guest GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. PAY-HISTORY-0039 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M1 GET own history [PAY-HISTORY-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0039 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M1 GET own history [PAY-HISTORY-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M1 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=10,000 rows with latest boundary; principal/view=Member M1 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M1 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=10,000 rows with latest boundary; principal/view=Member M1 GET own history; case input: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M1 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; UserId comes only from NameIdentifier; only M1 rows ordered PaymentDateUtc descending; DTO allowlist enforced [Đối chiếu cho biến thể: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M1 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. PAY-HISTORY-0040 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M2 GET own history [PAY-HISTORY-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0040 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M2 GET own history [PAY-HISTORY-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M2 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=10,000 rows with latest boundary; principal/view=Member M2 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M2 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=10,000 rows with latest boundary; principal/view=Member M2 GET own history; case input: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M2 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only M2 rows; M1 IDs and counts are absent; order newest first [Đối chiếu cho biến thể: GET /api/payments/me; fixture=10,000 rows with latest boundary; principal=Member M2 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. PAY-HISTORY-0041 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=10,000 rows with latest boundary; principal=Member M1 GET Admin all route [PAY-HISTORY-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0041 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=10,000 rows with latest boundary; principal=Member M1 GET Admin all route [PAY-HISTORY-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=10,000 rows with latest boundary; principal=Member M1 GET Admin all route'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=10,000 rows with latest boundary; principal/view=Member M1 GET Admin all route |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=10,000 rows with latest boundary; principal=Member M1 GET Admin all route]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=10,000 rows with latest boundary; principal/view=Member M1 GET Admin all route; case input: GET /api/payments; fixture=10,000 rows with latest boundary; principal=Member M1 GET Admin all route; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments; fixture=10,000 rows with latest boundary; principal=Member M1 GET Admin all route] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. PAY-HISTORY-0042 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=10,000 rows with latest boundary; principal=Admin A1 GET all history [PAY-HISTORY-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0042 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=10,000 rows with latest boundary; principal=Admin A1 GET all history [PAY-HISTORY-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=10,000 rows with latest boundary; principal=Admin A1 GET all history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=10,000 rows with latest boundary; principal/view=Admin A1 GET all history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=10,000 rows with latest boundary; principal=Admin A1 GET all history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=10,000 rows with latest boundary; principal/view=Admin A1 GET all history; case input: GET /api/payments; fixture=10,000 rows with latest boundary; principal=Admin A1 GET all history; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; all authorized rows ordered newest first; response contains only PaymentId, PlanType, Amount, PaymentDateUtc and Status; Admin list is currently unpaged [Đối chiếu cho biến thể: GET /api/payments; fixture=10,000 rows with latest boundary; principal=Admin A1 GET all history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. PAY-HISTORY-0043 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=anonymous GET /api/payments/me [PAY-HISTORY-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0043 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=anonymous GET /api/payments/me [PAY-HISTORY-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=anonymous GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=sensitive-column sentinel fixture; principal/view=anonymous GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=anonymous GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=sensitive-column sentinel fixture; principal/view=anonymous GET /api/payments/me; case input: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=anonymous GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=anonymous GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. PAY-HISTORY-0044 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Guest GET /api/payments/me [PAY-HISTORY-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0044 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Guest GET /api/payments/me [PAY-HISTORY-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Guest GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=sensitive-column sentinel fixture; principal/view=Guest GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Guest GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=sensitive-column sentinel fixture; principal/view=Guest GET /api/payments/me; case input: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Guest GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Guest GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. PAY-HISTORY-0045 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M1 GET own history [PAY-HISTORY-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0045 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M1 GET own history [PAY-HISTORY-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M1 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=sensitive-column sentinel fixture; principal/view=Member M1 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M1 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=sensitive-column sentinel fixture; principal/view=Member M1 GET own history; case input: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M1 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; UserId comes only from NameIdentifier; only M1 rows ordered PaymentDateUtc descending; DTO allowlist enforced [Đối chiếu cho biến thể: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M1 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. PAY-HISTORY-0046 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M2 GET own history [PAY-HISTORY-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0046 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M2 GET own history [PAY-HISTORY-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M2 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=sensitive-column sentinel fixture; principal/view=Member M2 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M2 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=sensitive-column sentinel fixture; principal/view=Member M2 GET own history; case input: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M2 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only M2 rows; M1 IDs and counts are absent; order newest first [Đối chiếu cho biến thể: GET /api/payments/me; fixture=sensitive-column sentinel fixture; principal=Member M2 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. PAY-HISTORY-0047 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Member M1 GET Admin all route [PAY-HISTORY-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0047 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Member M1 GET Admin all route [PAY-HISTORY-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Member M1 GET Admin all route'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=sensitive-column sentinel fixture; principal/view=Member M1 GET Admin all route |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Member M1 GET Admin all route]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=sensitive-column sentinel fixture; principal/view=Member M1 GET Admin all route; case input: GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Member M1 GET Admin all route; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Member M1 GET Admin all route] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. PAY-HISTORY-0048 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Admin A1 GET all history [PAY-HISTORY-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0048 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Admin A1 GET all history [PAY-HISTORY-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Admin A1 GET all history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=sensitive-column sentinel fixture; principal/view=Admin A1 GET all history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Admin A1 GET all history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=sensitive-column sentinel fixture; principal/view=Admin A1 GET all history; case input: GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Admin A1 GET all history; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; all authorized rows ordered newest first; response contains only PaymentId, PlanType, Amount, PaymentDateUtc and Status; Admin list is currently unpaged [Đối chiếu cho biến thể: GET /api/payments; fixture=sensitive-column sentinel fixture; principal=Admin A1 GET all history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. PAY-HISTORY-0049 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=anonymous GET /api/payments/me [PAY-HISTORY-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0049 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=anonymous GET /api/payments/me [PAY-HISTORY-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=anonymous GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=legacy imported rows mixed with new rows; principal/view=anonymous GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=anonymous GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=legacy imported rows mixed with new rows; principal/view=anonymous GET /api/payments/me; case input: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=anonymous GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=anonymous GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. PAY-HISTORY-0050 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Guest GET /api/payments/me [PAY-HISTORY-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0050 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Guest GET /api/payments/me [PAY-HISTORY-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Guest GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=legacy imported rows mixed with new rows; principal/view=Guest GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Guest GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=legacy imported rows mixed with new rows; principal/view=Guest GET /api/payments/me; case input: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Guest GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Guest GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. PAY-HISTORY-0051 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET own history [PAY-HISTORY-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0051 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET own history [PAY-HISTORY-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=legacy imported rows mixed with new rows; principal/view=Member M1 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=legacy imported rows mixed with new rows; principal/view=Member M1 GET own history; case input: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; UserId comes only from NameIdentifier; only M1 rows ordered PaymentDateUtc descending; DTO allowlist enforced [Đối chiếu cho biến thể: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. PAY-HISTORY-0052 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M2 GET own history [PAY-HISTORY-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0052 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M2 GET own history [PAY-HISTORY-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M2 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=legacy imported rows mixed with new rows; principal/view=Member M2 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M2 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=legacy imported rows mixed with new rows; principal/view=Member M2 GET own history; case input: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M2 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only M2 rows; M1 IDs and counts are absent; order newest first [Đối chiếu cho biến thể: GET /api/payments/me; fixture=legacy imported rows mixed with new rows; principal=Member M2 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. PAY-HISTORY-0053 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET Admin all route [PAY-HISTORY-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0053 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET Admin all route [PAY-HISTORY-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET Admin all route'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=legacy imported rows mixed with new rows; principal/view=Member M1 GET Admin all route |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET Admin all route]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=legacy imported rows mixed with new rows; principal/view=Member M1 GET Admin all route; case input: GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET Admin all route; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Member M1 GET Admin all route] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. PAY-HISTORY-0054 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Admin A1 GET all history [PAY-HISTORY-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0054 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Admin A1 GET all history [PAY-HISTORY-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Admin A1 GET all history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=legacy imported rows mixed with new rows; principal/view=Admin A1 GET all history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Admin A1 GET all history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=legacy imported rows mixed with new rows; principal/view=Admin A1 GET all history; case input: GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Admin A1 GET all history; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; all authorized rows ordered newest first; response contains only PaymentId, PlanType, Amount, PaymentDateUtc and Status; Admin list is currently unpaged [Đối chiếu cho biến thể: GET /api/payments; fixture=legacy imported rows mixed with new rows; principal=Admin A1 GET all history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. PAY-HISTORY-0055 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=anonymous GET /api/payments/me [PAY-HISTORY-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0055 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=anonymous GET /api/payments/me [PAY-HISTORY-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=anonymous GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=duplicate-time rows for multiple users; principal/view=anonymous GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=anonymous GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=duplicate-time rows for multiple users; principal/view=anonymous GET /api/payments/me; case input: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=anonymous GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=anonymous GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. PAY-HISTORY-0056 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Guest GET /api/payments/me [PAY-HISTORY-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0056 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Guest GET /api/payments/me [PAY-HISTORY-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Guest GET /api/payments/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=duplicate-time rows for multiple users; principal/view=Guest GET /api/payments/me |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Guest GET /api/payments/me]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=duplicate-time rows for multiple users; principal/view=Guest GET /api/payments/me; case input: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Guest GET /api/payments/me; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Guest GET /api/payments/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. PAY-HISTORY-0057 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M1 GET own history [PAY-HISTORY-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0057 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M1 GET own history [PAY-HISTORY-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M1 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=duplicate-time rows for multiple users; principal/view=Member M1 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M1 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=duplicate-time rows for multiple users; principal/view=Member M1 GET own history; case input: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M1 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; UserId comes only from NameIdentifier; only M1 rows ordered PaymentDateUtc descending; DTO allowlist enforced [Đối chiếu cho biến thể: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M1 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. PAY-HISTORY-0058 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M2 GET own history [PAY-HISTORY-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0058 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M2 GET own history [PAY-HISTORY-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M2 GET own history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=duplicate-time rows for multiple users; principal/view=Member M2 GET own history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M2 GET own history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=duplicate-time rows for multiple users; principal/view=Member M2 GET own history; case input: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M2 GET own history; request data/action: GET /api/payments/me; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only M2 rows; M1 IDs and counts are absent; order newest first [Đối chiếu cho biến thể: GET /api/payments/me; fixture=duplicate-time rows for multiple users; principal=Member M2 GET own history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. PAY-HISTORY-0059 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Member M1 GET Admin all route [PAY-HISTORY-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0059 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Member M1 GET Admin all route [PAY-HISTORY-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Member M1 GET Admin all route'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=duplicate-time rows for multiple users; principal/view=Member M1 GET Admin all route |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Member M1 GET Admin all route]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=duplicate-time rows for multiple users; principal/view=Member M1 GET Admin all route; case input: GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Member M1 GET Admin all route; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment result data [Đối chiếu cho biến thể: GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Member M1 GET Admin all route] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. PAY-HISTORY-0060 — Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Admin A1 GET all history [PAY-HISTORY-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | PAY-HISTORY-0060 |
| 3 | **Tên kiểm thử** | Phân quyền & truy vấn sổ cái lịch sử Payment — GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Admin A1 GET all history [PAY-HISTORY-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history authorization and query' khi 'Ledger dataset × principal/route' bằng dữ liệu 'GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Admin A1 GET all history'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Dataset=duplicate-time rows for multiple users; principal/view=Admin A1 GET all history |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token, payment rows, role và config đúng TestData; ghi số dòng/snapshot ban đầu. 3) Thực hiện chính xác: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Admin A1 GET all history]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Dataset=duplicate-time rows for multiple users; principal/view=Admin A1 GET all history; case input: GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Admin A1 GET all history; request data/action: GET /api/payments; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu auth, UserId scope, ordering/count và property allowlist; không lộ PAN/CVV/CardLast4/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; all authorized rows ordered newest first; response contains only PaymentId, PlanType, Amount, PaymentDateUtc and Status; Admin list is currently unpaged [Đối chiếu cho biến thể: GET /api/payments; fixture=duplicate-time rows for multiple users; principal=Admin A1 GET all history] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine/GetAll; PaymentApplicationService.GetPaymentsByUserAsync/GetAllPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
