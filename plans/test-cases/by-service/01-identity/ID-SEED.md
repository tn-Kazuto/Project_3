# ID-SEED — Seed dữ liệu và khởi động

- **Service / Thư mục:** `01-identity` — Identity - Auth - Users (backend)
- **Mã nguồn đối chiếu:** `backend/`
- **Tổng số test case:** **60** (`Critical`: 60 · `Major`: 0 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `ID-SEED-0001` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0001] | Critical | Untested |
| 2 | `ID-SEED-0002` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0002] | Critical | Untested |
| 3 | `ID-SEED-0003` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0003] | Critical | Untested |
| 4 | `ID-SEED-0004` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0004] | Critical | Untested |
| 5 | `ID-SEED-0005` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0005] | Critical | Untested |
| 6 | `ID-SEED-0006` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0006] | Critical | Untested |
| 7 | `ID-SEED-0007` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0007] | Critical | Untested |
| 8 | `ID-SEED-0008` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0008] | Critical | Untested |
| 9 | `ID-SEED-0009` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0009] | Critical | Untested |
| 10 | `ID-SEED-0010` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0010] | Critical | Untested |
| 11 | `ID-SEED-0011` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0011] | Critical | Untested |
| 12 | `ID-SEED-0012` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0012] | Critical | Untested |
| 13 | `ID-SEED-0013` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0013] | Critical | Untested |
| 14 | `ID-SEED-0014` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0014] | Critical | Untested |
| 15 | `ID-SEED-0015` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0015] | Critical | Untested |
| 16 | `ID-SEED-0016` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0016] | Critical | Untested |
| 17 | `ID-SEED-0017` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0017] | Critical | Untested |
| 18 | `ID-SEED-0018` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0018] | Critical | Untested |
| 19 | `ID-SEED-0019` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0019] | Critical | Untested |
| 20 | `ID-SEED-0020` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0020] | Critical | Untested |
| 21 | `ID-SEED-0021` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0021] | Critical | Untested |
| 22 | `ID-SEED-0022` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0022] | Critical | Untested |
| 23 | `ID-SEED-0023` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0023] | Critical | Untested |
| 24 | `ID-SEED-0024` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0024] | Critical | Untested |
| 25 | `ID-SEED-0025` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0025] | Critical | Untested |
| 26 | `ID-SEED-0026` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0026] | Critical | Untested |
| 27 | `ID-SEED-0027` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0027] | Critical | Untested |
| 28 | `ID-SEED-0028` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0028] | Critical | Untested |
| 29 | `ID-SEED-0029` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0029] | Critical | Untested |
| 30 | `ID-SEED-0030` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0030] | Critical | Untested |
| 31 | `ID-SEED-0031` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0031] | Critical | Untested |
| 32 | `ID-SEED-0032` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0032] | Critical | Untested |
| 33 | `ID-SEED-0033` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0033] | Critical | Untested |
| 34 | `ID-SEED-0034` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0034] | Critical | Untested |
| 35 | `ID-SEED-0035` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0035] | Critical | Untested |
| 36 | `ID-SEED-0036` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0036] | Critical | Untested |
| 37 | `ID-SEED-0037` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0037] | Critical | Untested |
| 38 | `ID-SEED-0038` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0038] | Critical | Untested |
| 39 | `ID-SEED-0039` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0039] | Critical | Untested |
| 40 | `ID-SEED-0040` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0040] | Critical | Untested |
| 41 | `ID-SEED-0041` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0041] | Critical | Untested |
| 42 | `ID-SEED-0042` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0042] | Critical | Untested |
| 43 | `ID-SEED-0043` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0043] | Critical | Untested |
| 44 | `ID-SEED-0044` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0044] | Critical | Untested |
| 45 | `ID-SEED-0045` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0045] | Critical | Untested |
| 46 | `ID-SEED-0046` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0046] | Critical | Untested |
| 47 | `ID-SEED-0047` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0047] | Critical | Untested |
| 48 | `ID-SEED-0048` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0048] | Critical | Untested |
| 49 | `ID-SEED-0049` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0049] | Critical | Untested |
| 50 | `ID-SEED-0050` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0050] | Critical | Untested |
| 51 | `ID-SEED-0051` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0051] | Critical | Untested |
| 52 | `ID-SEED-0052` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0052] | Critical | Untested |
| 53 | `ID-SEED-0053` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0053] | Critical | Untested |
| 54 | `ID-SEED-0054` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0054] | Critical | Untested |
| 55 | `ID-SEED-0055` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0055] | Critical | Untested |
| 56 | `ID-SEED-0056` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0056] | Critical | Untested |
| 57 | `ID-SEED-0057` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0057] | Critical | Untested |
| 58 | `ID-SEED-0058` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0058] | Critical | Untested |
| 59 | `ID-SEED-0059` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0059] | Critical | Untested |
| 60 | `ID-SEED-0060` | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0060] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. ID-SEED-0001 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0001 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=null; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=null; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=null; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=null; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. ID-SEED-0002 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0002 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=null; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=null; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=null; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=null; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. ID-SEED-0003 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0003 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=null; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=null; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=null; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=null; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. ID-SEED-0004 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0004 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=null; measuredUtf8Bytes=0 [ID-SEED-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=null; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=null; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=null; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=null; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. ID-SEED-0005 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0005 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=empty; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=empty; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=empty; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=empty; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. ID-SEED-0006 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0006 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=empty; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=empty; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=empty; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=empty; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. ID-SEED-0007 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0007 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=empty; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=empty; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=empty; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=empty; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. ID-SEED-0008 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0008 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=empty; measuredUtf8Bytes=0 [ID-SEED-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=empty; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=empty; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=empty; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=empty; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. ID-SEED-0009 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0009 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. ID-SEED-0010 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0010 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. ID-SEED-0011 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0011 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. ID-SEED-0012 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0012 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15 [ID-SEED-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=15 ASCII chars; measuredUtf8Bytes=15] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. ID-SEED-0013 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0013 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. ID-SEED-0014 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0014 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. ID-SEED-0015 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0015 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. ID-SEED-0016 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0016 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16 [ID-SEED-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=16 ASCII chars; measuredUtf8Bytes=16] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. ID-SEED-0017 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0017 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. ID-SEED-0018 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0018 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. ID-SEED-0019 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0019 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. ID-SEED-0020 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0020 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17 [ID-SEED-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=17 ASCII chars; measuredUtf8Bytes=17] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. ID-SEED-0021 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0021 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. ID-SEED-0022 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0022 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. ID-SEED-0023 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0023 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. ID-SEED-0024 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0024 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32 [ID-SEED-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=32 ASCII chars; measuredUtf8Bytes=32] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. ID-SEED-0025 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0025 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. ID-SEED-0026 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0026 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. ID-SEED-0027 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0027 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. ID-SEED-0028 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0028 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71 [ID-SEED-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=71 ASCII chars; measuredUtf8Bytes=71] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. ID-SEED-0029 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0029 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. ID-SEED-0030 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0030 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. ID-SEED-0031 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0031 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. ID-SEED-0032 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0032 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72 [ID-SEED-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=72 ASCII chars; measuredUtf8Bytes=72] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. ID-SEED-0033 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0033 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. ID-SEED-0034 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0034 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. ID-SEED-0035 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0035 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. ID-SEED-0036 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0036 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73 [ID-SEED-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=73 ASCII chars; measuredUtf8Bytes=73] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. ID-SEED-0037 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0037 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=8 x é; measuredUtf8Bytes=16'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=8 x é; measuredUtf8Bytes=16; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. ID-SEED-0038 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0038 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=8 x é; measuredUtf8Bytes=16'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=8 x é; measuredUtf8Bytes=16; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. ID-SEED-0039 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0039 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=8 x é; measuredUtf8Bytes=16'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=8 x é; measuredUtf8Bytes=16; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. ID-SEED-0040 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0040 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16 [ID-SEED-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=8 x é; measuredUtf8Bytes=16'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=8 x é; measuredUtf8Bytes=16; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=8 x é; measuredUtf8Bytes=16] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. ID-SEED-0041 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0041 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=7 x é; measuredUtf8Bytes=14'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=7 x é; measuredUtf8Bytes=14; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. ID-SEED-0042 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0042 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=7 x é; measuredUtf8Bytes=14'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=7 x é; measuredUtf8Bytes=14; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. ID-SEED-0043 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0043 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=7 x é; measuredUtf8Bytes=14'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=7 x é; measuredUtf8Bytes=14; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. ID-SEED-0044 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0044 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14 [ID-SEED-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=7 x é; measuredUtf8Bytes=14'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=7 x é; measuredUtf8Bytes=14; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=7 x é; measuredUtf8Bytes=14] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. ID-SEED-0045 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0045 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. ID-SEED-0046 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0046 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. ID-SEED-0047 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0047 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. ID-SEED-0048 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0048 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24 [ID-SEED-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=8 x euro sign; measuredUtf8Bytes=24] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. ID-SEED-0049 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0049 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. ID-SEED-0050 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0050 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. ID-SEED-0051 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0051 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. ID-SEED-0052 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0052 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72 [ID-SEED-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer completes; exactly one Admin; password stored as BCrypt hash; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=24 x euro sign; measuredUtf8Bytes=72] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. ID-SEED-0053 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0053 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. ID-SEED-0054 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0054 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. ID-SEED-0055 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0055 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. ID-SEED-0056 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0056 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75 [ID-SEED-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=25 x euro sign; measuredUtf8Bytes=75] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. ID-SEED-0057 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0057 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=empty-database] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=empty-database; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=empty-database — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=empty-database; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=empty-database — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. ID-SEED-0058 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0058 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-matches] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-matches; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: No duplicate Admin; unchanged matching hash does not require rotation; account count stable [Đối chiếu cho biến thể: DatabaseState=admin-hash-matches — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. ID-SEED-0059 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0059 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=admin-hash-differs] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=admin-hash-differs; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=admin-hash-differs — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. ID-SEED-0060 — Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | ID-SEED-0060 |
| 3 | **Tên kiểm thử** | Bảo mật khởi tạo & Seed dữ liệu ban đầu [DatabaseState=demo-users-exist] — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0 [ID-SEED-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Seed/bootstrap security' khi 'UTF-8 password byte vector × initial database state' bằng dữ liệu 'Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set seed credentials/config/database state đúng TestData; start initializer và ghi startup logs đã che secret. 3) Thực hiện chính xác: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: DatabaseState=demo-users-exist; isolated SQL DB; no production secrets; case input: Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0; request/action: Start Identity host/initializer with configuration and database state from TestData; no HTTP request unless explicitly named |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu số lượng/role user seed, cấu hình thiếu/sai và log đã che credential; chạy lại phải idempotent nếu case yêu cầu. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Initializer rejects invalid seed password before creating Admin; no default password; no secret logged [Đối chiếu cho biến thể: DatabaseState=demo-users-exist — Seed:AdminPassword=16 spaces; IsNullOrWhiteSpace; measuredUtf8Bytes=0] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: DbInitializer.ValidateSeedPassword; DbInitializer.InitializeAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
