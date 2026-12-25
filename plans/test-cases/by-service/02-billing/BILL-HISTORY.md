# BILL-HISTORY — Lịch sử billing

- **Service / Thư mục:** `02-billing` — Billing - Subscription
- **Mã nguồn đối chiếu:** `services/billing/`
- **Tổng số test case:** **60** (`Critical`: 0 · `Major`: 60 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `BILL-HISTORY-0001` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=anonymous] — GET /api/payments/me; ledgerFixture=empty ledger; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0001] | Major | Untested |
| 2 | `BILL-HISTORY-0002` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Guest] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0002] | Major | Untested |
| 3 | `BILL-HISTORY-0003` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Member 2001] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0003] | Major | Untested |
| 4 | `BILL-HISTORY-0004` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Chef 3001] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0004] | Major | Untested |
| 5 | `BILL-HISTORY-0005` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Admin 9001] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0005] | Major | Untested |
| 6 | `BILL-HISTORY-0006` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger] — GET /api/payments/me; ledgerFixture=empty ledger; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0006] | Major | Untested |
| 7 | `BILL-HISTORY-0007` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0007] | Major | Untested |
| 8 | `BILL-HISTORY-0008` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0008] | Major | Untested |
| 9 | `BILL-HISTORY-0009` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0009] | Major | Untested |
| 10 | `BILL-HISTORY-0010` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0010] | Major | Untested |
| 11 | `BILL-HISTORY-0011` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0011] | Major | Untested |
| 12 | `BILL-HISTORY-0012` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0012] | Major | Untested |
| 13 | `BILL-HISTORY-0013` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0013] | Major | Untested |
| 14 | `BILL-HISTORY-0014` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0014] | Major | Untested |
| 15 | `BILL-HISTORY-0015` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0015] | Major | Untested |
| 16 | `BILL-HISTORY-0016` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0016] | Major | Untested |
| 17 | `BILL-HISTORY-0017` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0017] | Major | Untested |
| 18 | `BILL-HISTORY-0018` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0018] | Major | Untested |
| 19 | `BILL-HISTORY-0019` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0019] | Major | Untested |
| 20 | `BILL-HISTORY-0020` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0020] | Major | Untested |
| 21 | `BILL-HISTORY-0021` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0021] | Major | Untested |
| 22 | `BILL-HISTORY-0022` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0022] | Major | Untested |
| 23 | `BILL-HISTORY-0023` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0023] | Major | Untested |
| 24 | `BILL-HISTORY-0024` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0024] | Major | Untested |
| 25 | `BILL-HISTORY-0025` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0025] | Major | Untested |
| 26 | `BILL-HISTORY-0026` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0026] | Major | Untested |
| 27 | `BILL-HISTORY-0027` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0027] | Major | Untested |
| 28 | `BILL-HISTORY-0028` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0028] | Major | Untested |
| 29 | `BILL-HISTORY-0029` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0029] | Major | Untested |
| 30 | `BILL-HISTORY-0030` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0030] | Major | Untested |
| 31 | `BILL-HISTORY-0031` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0031] | Major | Untested |
| 32 | `BILL-HISTORY-0032` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0032] | Major | Untested |
| 33 | `BILL-HISTORY-0033` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0033] | Major | Untested |
| 34 | `BILL-HISTORY-0034` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0034] | Major | Untested |
| 35 | `BILL-HISTORY-0035` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0035] | Major | Untested |
| 36 | `BILL-HISTORY-0036` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0036] | Major | Untested |
| 37 | `BILL-HISTORY-0037` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0037] | Major | Untested |
| 38 | `BILL-HISTORY-0038` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0038] | Major | Untested |
| 39 | `BILL-HISTORY-0039` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0039] | Major | Untested |
| 40 | `BILL-HISTORY-0040` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0040] | Major | Untested |
| 41 | `BILL-HISTORY-0041` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0041] | Major | Untested |
| 42 | `BILL-HISTORY-0042` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0042] | Major | Untested |
| 43 | `BILL-HISTORY-0043` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0043] | Major | Untested |
| 44 | `BILL-HISTORY-0044` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0044] | Major | Untested |
| 45 | `BILL-HISTORY-0045` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0045] | Major | Untested |
| 46 | `BILL-HISTORY-0046` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0046] | Major | Untested |
| 47 | `BILL-HISTORY-0047` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0047] | Major | Untested |
| 48 | `BILL-HISTORY-0048` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0048] | Major | Untested |
| 49 | `BILL-HISTORY-0049` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0049] | Major | Untested |
| 50 | `BILL-HISTORY-0050` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0050] | Major | Untested |
| 51 | `BILL-HISTORY-0051` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0051] | Major | Untested |
| 52 | `BILL-HISTORY-0052` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0052] | Major | Untested |
| 53 | `BILL-HISTORY-0053` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0053] | Major | Untested |
| 54 | `BILL-HISTORY-0054` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0054] | Major | Untested |
| 55 | `BILL-HISTORY-0055` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0055] | Major | Untested |
| 56 | `BILL-HISTORY-0056` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0056] | Major | Untested |
| 57 | `BILL-HISTORY-0057` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0057] | Major | Untested |
| 58 | `BILL-HISTORY-0058` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0058] | Major | Untested |
| 59 | `BILL-HISTORY-0059` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0059] | Major | Untested |
| 60 | `BILL-HISTORY-0060` | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0060] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. BILL-HISTORY-0001 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=anonymous] — GET /api/payments/me; ledgerFixture=empty ledger; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0001 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=anonymous] — GET /api/payments/me; ledgerFixture=empty ledger; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=empty ledger; actor=anonymous; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty ledger; actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty ledger · actor=anonymous — GET /api/payments/me; ledgerFixture=empty ledger; actor=anonymous; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty ledger · actor=anonymous] Fixture: Ledger fixture=empty ledger; actor=anonymous; case input: GET /api/payments/me; ledgerFixture=empty ledger; actor=anonymous; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: Ledger fixture=empty ledger · actor=anonymous — GET /api/payments/me; ledgerFixture=empty ledger; actor=anonymous; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. BILL-HISTORY-0002 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Guest] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0002 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Guest] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=empty ledger; actor=Guest; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty ledger; actor=Guest |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty ledger · actor=Guest — GET /api/payments/me; ledgerFixture=empty ledger; actor=Guest; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty ledger · actor=Guest] Fixture: Ledger fixture=empty ledger; actor=Guest; case input: GET /api/payments/me; ledgerFixture=empty ledger; actor=Guest; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: Ledger fixture=empty ledger · actor=Guest — GET /api/payments/me; ledgerFixture=empty ledger; actor=Guest; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. BILL-HISTORY-0003 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Member 2001] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0003 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Member 2001] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=empty ledger; actor=Member 2001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty ledger; actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty ledger · actor=Member 2001 — GET /api/payments/me; ledgerFixture=empty ledger; actor=Member 2001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty ledger · actor=Member 2001] Fixture: Ledger fixture=empty ledger; actor=Member 2001; case input: GET /api/payments/me; ledgerFixture=empty ledger; actor=Member 2001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: Ledger fixture=empty ledger · actor=Member 2001 — GET /api/payments/me; ledgerFixture=empty ledger; actor=Member 2001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. BILL-HISTORY-0004 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Chef 3001] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0004 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Chef 3001] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=empty ledger; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty ledger; actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty ledger · actor=Chef 3001 — GET /api/payments/me; ledgerFixture=empty ledger; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty ledger · actor=Chef 3001] Fixture: Ledger fixture=empty ledger; actor=Chef 3001; case input: GET /api/payments/me; ledgerFixture=empty ledger; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: Ledger fixture=empty ledger · actor=Chef 3001 — GET /api/payments/me; ledgerFixture=empty ledger; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. BILL-HISTORY-0005 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Admin 9001] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0005 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger · actor=Admin 9001] — GET /api/payments/me; ledgerFixture=empty ledger; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=empty ledger; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty ledger; actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty ledger · actor=Admin 9001 — GET /api/payments/me; ledgerFixture=empty ledger; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty ledger · actor=Admin 9001] Fixture: Ledger fixture=empty ledger; actor=Admin 9001; case input: GET /api/payments/me; ledgerFixture=empty ledger; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: Ledger fixture=empty ledger · actor=Admin 9001 — GET /api/payments/me; ledgerFixture=empty ledger; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. BILL-HISTORY-0006 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger] — GET /api/payments/me; ledgerFixture=empty ledger; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0006 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing [Ledger fixture=empty ledger] — GET /api/payments/me; ledgerFixture=empty ledger; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=empty ledger; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty ledger; actor=valid role with missing subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty ledger — GET /api/payments/me; ledgerFixture=empty ledger; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=empty ledger; actor=valid role with missing subject; case input: GET /api/payments/me; ledgerFixture=empty ledger; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: Ledger fixture=empty ledger — GET /api/payments/me; ledgerFixture=empty ledger; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. BILL-HISTORY-0007 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0007 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own completed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own completed payment; actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own completed payment; actor=anonymous; case input: GET /api/payments/me; ledgerFixture=one own completed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. BILL-HISTORY-0008 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0008 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own completed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own completed payment; actor=Guest |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own completed payment; actor=Guest; case input: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. BILL-HISTORY-0009 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0009 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own completed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own completed payment; actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own completed payment; actor=Member 2001; case input: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. BILL-HISTORY-0010 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0010 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own completed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own completed payment; actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own completed payment; actor=Chef 3001; case input: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. BILL-HISTORY-0011 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0011 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own completed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own completed payment; actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own completed payment; actor=Admin 9001; case input: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. BILL-HISTORY-0012 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0012 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own completed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own completed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own completed payment; actor=valid role with missing subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own completed payment; actor=valid role with missing subject; case input: GET /api/payments/me; ledgerFixture=one own completed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own completed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. BILL-HISTORY-0013 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0013 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own failed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own failed payment; actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own failed payment; actor=anonymous; case input: GET /api/payments/me; ledgerFixture=one own failed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=anonymous; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. BILL-HISTORY-0014 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0014 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own failed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own failed payment; actor=Guest |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own failed payment; actor=Guest; case input: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Guest; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. BILL-HISTORY-0015 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0015 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own failed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own failed payment; actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own failed payment; actor=Member 2001; case input: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Member 2001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. BILL-HISTORY-0016 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0016 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own failed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own failed payment; actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own failed payment; actor=Chef 3001; case input: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. BILL-HISTORY-0017 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0017 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own failed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own failed payment; actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own failed payment; actor=Admin 9001; case input: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. BILL-HISTORY-0018 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0018 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=one own failed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=one own failed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=one own failed payment; actor=valid role with missing subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=one own failed payment; actor=valid role with missing subject; case input: GET /api/payments/me; ledgerFixture=one own failed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=one own failed payment; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. BILL-HISTORY-0019 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0019 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=anonymous; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed own completed/failed statuses; actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=anonymous; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=mixed own completed/failed statuses; actor=anonymous; case input: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=anonymous; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=anonymous; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. BILL-HISTORY-0020 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0020 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Guest; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed own completed/failed statuses; actor=Guest |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Guest; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=mixed own completed/failed statuses; actor=Guest; case input: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Guest; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Guest; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. BILL-HISTORY-0021 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0021 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Member 2001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed own completed/failed statuses; actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Member 2001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=mixed own completed/failed statuses; actor=Member 2001; case input: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Member 2001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Member 2001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. BILL-HISTORY-0022 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0022 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed own completed/failed statuses; actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=mixed own completed/failed statuses; actor=Chef 3001; case input: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. BILL-HISTORY-0023 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0023 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed own completed/failed statuses; actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=mixed own completed/failed statuses; actor=Admin 9001; case input: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. BILL-HISTORY-0024 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0024 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed own completed/failed statuses; actor=valid role with missing subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=mixed own completed/failed statuses; actor=valid role with missing subject; case input: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=mixed own completed/failed statuses; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. BILL-HISTORY-0025 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0025 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=anonymous; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=20 own payments in different dates; actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=anonymous; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=20 own payments in different dates; actor=anonymous; case input: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=anonymous; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=anonymous; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. BILL-HISTORY-0026 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0026 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Guest; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=20 own payments in different dates; actor=Guest |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Guest; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=20 own payments in different dates; actor=Guest; case input: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Guest; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Guest; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. BILL-HISTORY-0027 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0027 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Member 2001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=20 own payments in different dates; actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Member 2001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=20 own payments in different dates; actor=Member 2001; case input: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Member 2001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Member 2001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. BILL-HISTORY-0028 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0028 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=20 own payments in different dates; actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=20 own payments in different dates; actor=Chef 3001; case input: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. BILL-HISTORY-0029 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0029 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=20 own payments in different dates; actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=20 own payments in different dates; actor=Admin 9001; case input: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. BILL-HISTORY-0030 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0030 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=20 own payments in different dates; actor=valid role with missing subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=20 own payments in different dates; actor=valid role with missing subject; case input: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=20 own payments in different dates; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. BILL-HISTORY-0031 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0031 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=anonymous; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=same timestamp rows with deterministic fixture order; actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=anonymous; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=same timestamp rows with deterministic fixture order; actor=anonymous; case input: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=anonymous; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=anonymous; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. BILL-HISTORY-0032 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0032 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Guest; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=same timestamp rows with deterministic fixture order; actor=Guest |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Guest; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=same timestamp rows with deterministic fixture order; actor=Guest; case input: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Guest; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Guest; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. BILL-HISTORY-0033 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0033 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Member 2001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=same timestamp rows with deterministic fixture order; actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Member 2001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=same timestamp rows with deterministic fixture order; actor=Member 2001; case input: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Member 2001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Member 2001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. BILL-HISTORY-0034 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0034 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=same timestamp rows with deterministic fixture order; actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=same timestamp rows with deterministic fixture order; actor=Chef 3001; case input: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. BILL-HISTORY-0035 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0035 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=same timestamp rows with deterministic fixture order; actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=same timestamp rows with deterministic fixture order; actor=Admin 9001; case input: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. BILL-HISTORY-0036 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0036 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=same timestamp rows with deterministic fixture order; actor=valid role with missing subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=same timestamp rows with deterministic fixture order; actor=valid role with missing subject; case input: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=same timestamp rows with deterministic fixture order; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. BILL-HISTORY-0037 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0037 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=anonymous; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=payments exist for other user only; actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=anonymous; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=payments exist for other user only; actor=anonymous; case input: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=anonymous; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=anonymous; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. BILL-HISTORY-0038 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0038 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Guest; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=payments exist for other user only; actor=Guest |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Guest; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=payments exist for other user only; actor=Guest; case input: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Guest; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Guest; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. BILL-HISTORY-0039 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0039 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Member 2001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=payments exist for other user only; actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Member 2001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=payments exist for other user only; actor=Member 2001; case input: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Member 2001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Member 2001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. BILL-HISTORY-0040 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0040 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=payments exist for other user only; actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=payments exist for other user only; actor=Chef 3001; case input: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. BILL-HISTORY-0041 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0041 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=payments exist for other user only; actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=payments exist for other user only; actor=Admin 9001; case input: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. BILL-HISTORY-0042 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0042 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=payments exist for other user only; actor=valid role with missing subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=payments exist for other user only; actor=valid role with missing subject; case input: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=payments exist for other user only; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. BILL-HISTORY-0043 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0043 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=anonymous; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=own plus other-user payment rows; actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=anonymous; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=own plus other-user payment rows; actor=anonymous; case input: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=anonymous; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=anonymous; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. BILL-HISTORY-0044 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0044 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Guest; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=own plus other-user payment rows; actor=Guest |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Guest; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=own plus other-user payment rows; actor=Guest; case input: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Guest; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Guest; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. BILL-HISTORY-0045 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0045 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Member 2001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=own plus other-user payment rows; actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Member 2001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=own plus other-user payment rows; actor=Member 2001; case input: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Member 2001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Member 2001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. BILL-HISTORY-0046 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0046 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=own plus other-user payment rows; actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=own plus other-user payment rows; actor=Chef 3001; case input: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. BILL-HISTORY-0047 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0047 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=own plus other-user payment rows; actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=own plus other-user payment rows; actor=Admin 9001; case input: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. BILL-HISTORY-0048 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0048 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=own plus other-user payment rows; actor=valid role with missing subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=own plus other-user payment rows; actor=valid role with missing subject; case input: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=own plus other-user payment rows; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. BILL-HISTORY-0049 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0049 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=anonymous; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=legacy rows with nullable share amounts; actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=anonymous; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=legacy rows with nullable share amounts; actor=anonymous; case input: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=anonymous; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=anonymous; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. BILL-HISTORY-0050 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0050 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Guest; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=legacy rows with nullable share amounts; actor=Guest |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Guest; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=legacy rows with nullable share amounts; actor=Guest; case input: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Guest; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Guest; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. BILL-HISTORY-0051 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0051 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Member 2001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=legacy rows with nullable share amounts; actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Member 2001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=legacy rows with nullable share amounts; actor=Member 2001; case input: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Member 2001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Member 2001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. BILL-HISTORY-0052 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0052 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=legacy rows with nullable share amounts; actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=legacy rows with nullable share amounts; actor=Chef 3001; case input: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. BILL-HISTORY-0053 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0053 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=legacy rows with nullable share amounts; actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=legacy rows with nullable share amounts; actor=Admin 9001; case input: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. BILL-HISTORY-0054 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0054 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=legacy rows with nullable share amounts; actor=valid role with missing subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=legacy rows with nullable share amounts; actor=valid role with missing subject; case input: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=legacy rows with nullable share amounts; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. BILL-HISTORY-0055 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0055 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=anonymous; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=anonymous; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=anonymous; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=anonymous; case input: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=anonymous; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=anonymous; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. BILL-HISTORY-0056 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0056 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Guest; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Guest; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Guest |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Guest; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Guest; case input: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Guest; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Guest; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. BILL-HISTORY-0057 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0057 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Member 2001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Member 2001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Member 2001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Member 2001; case input: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Member 2001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Member 2001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. BILL-HISTORY-0058 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0058 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Chef 3001; case input: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Chef 3001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. BILL-HISTORY-0059 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0059 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Admin 9001; case input: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; only caller UserId rows, descending PaymentDateUtc; response exposes PaymentId/PlanType/Amount/PaymentDate/Status only, never PAN/CVV/key [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=Admin 9001; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. BILL-HISTORY-0060 — Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | BILL-HISTORY-0060 |
| 3 | **Tên kiểm thử** | Lịch sử thanh toán & ẩn dữ liệu thẻ trên Billing — GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count [BILL-HISTORY-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment history and privacy' khi 'Payment ledger fixture × authenticated role' bằng dữ liệu 'GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=valid role with missing subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Ledger fixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=valid role with missing subject; case input: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count; request data/action: GET /api/payments/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; no payment rows returned for unauthorized actor [Đối chiếu cho biến thể: GET /api/payments/me; ledgerFixture=large ledger with PAN/CVV sentinel columns in backing fixture; actor=valid role with missing subject; inspect JSON fields, row ownership, ordering and count] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: PaymentsController.GetMine; BillingApplicationService.GetPaymentsAsync; BillingPaymentDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
