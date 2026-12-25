# PAY-STARTUP — Khởi động service Payment

- **Service / Thư mục:** `03-payment` — Payment
- **Mã nguồn đối chiếu:** `services/payment/`
- **Tổng số test case:** **10** (`Critical`: 0 · `Major`: 10 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `PAY-STARTUP-0001` | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe succeeds [PAY-STARTUP-0001] | Major | Untested |
| 2 | `PAY-STARTUP-0002` | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0002] | Major | Untested |
| 3 | `PAY-STARTUP-0003` | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection missing; probe=GET /health database probe succeeds [PAY-STARTUP-0003] | Major | Untested |
| 4 | `PAY-STARTUP-0004` | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection missing; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0004] | Major | Untested |
| 5 | `PAY-STARTUP-0005` | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=LegacyConnection missing; probe=GET /health database probe succeeds [PAY-STARTUP-0005] | Major | Untested |
| 6 | `PAY-STARTUP-0006` | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=LegacyConnection missing; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0006] | Major | Untested |
| 7 | `PAY-STARTUP-0007` | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=JWT key missing or below minimum length; probe=GET /health database probe succeeds [PAY-STARTUP-0007] | Major | Untested |
| 8 | `PAY-STARTUP-0008` | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=JWT key missing or below minimum length; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0008] | Major | Untested |
| 9 | `PAY-STARTUP-0009` | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=Payment database unavailable after startup; probe=GET /health database probe succeeds [PAY-STARTUP-0009] | Major | Untested |
| 10 | `PAY-STARTUP-0010` | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=Payment database unavailable after startup; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0010] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. PAY-STARTUP-0001 — Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe succeeds [PAY-STARTUP-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | PAY-STARTUP-0001 |
| 3 | **Tên kiểm thử** | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe succeeds [PAY-STARTUP-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment startup and health' khi 'Deployment configuration × database health state' bằng dữ liệu 'startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Condition=PaymentConnection configured and SQL reachable; isolated configuration and SQL test instance |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set/omit Payment connection string và service key đúng TestData; start Payment host, request /health và capture sanitized logs. 3) Thực hiện chính xác: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Condition=PaymentConnection configured and SQL reachable; isolated configuration and SQL test instance; case input: startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe succeeds; request data/action: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu host startup, `/health` status/body và sanitized logs với connection/config state. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Host starts after EnsureCreated and legacy import; /health returns 200 status=healthy only while Payment DB is reachable [Đối chiếu cho biến thể: startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program required configuration, EnsureCreatedAsync, ImportLegacyDataAsync and /health endpoint. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. PAY-STARTUP-0002 — Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | PAY-STARTUP-0002 |
| 3 | **Tên kiểm thử** | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment startup and health' khi 'Deployment configuration × database health state' bằng dữ liệu 'startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe fails or startup cannot reach database'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Condition=PaymentConnection configured and SQL reachable; isolated configuration and SQL test instance |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set/omit Payment connection string và service key đúng TestData; start Payment host, request /health và capture sanitized logs. 3) Thực hiện chính xác: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe fails or startup cannot reach database]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Condition=PaymentConnection configured and SQL reachable; isolated configuration and SQL test instance; case input: startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe fails or startup cannot reach database; request data/action: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 503. Đối chiếu host startup, `/health` status/body và sanitized logs với connection/config state. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Health returns 503 when host is serving but database cannot connect; startup database/import failures are explicit and do not report healthy [Đối chiếu cho biến thể: startup=PaymentConnection configured and SQL reachable; probe=GET /health database probe fails or startup cannot reach database] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program required configuration, EnsureCreatedAsync, ImportLegacyDataAsync and /health endpoint. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. PAY-STARTUP-0003 — Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection missing; probe=GET /health database probe succeeds [PAY-STARTUP-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | PAY-STARTUP-0003 |
| 3 | **Tên kiểm thử** | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection missing; probe=GET /health database probe succeeds [PAY-STARTUP-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment startup and health' khi 'Deployment configuration × database health state' bằng dữ liệu 'startup=PaymentConnection missing; probe=GET /health database probe succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Condition=PaymentConnection missing; isolated configuration and SQL test instance |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set/omit Payment connection string và service key đúng TestData; start Payment host, request /health và capture sanitized logs. 3) Thực hiện chính xác: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: startup=PaymentConnection missing; probe=GET /health database probe succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Condition=PaymentConnection missing; isolated configuration and SQL test instance; case input: startup=PaymentConnection missing; probe=GET /health database probe succeeds; request data/action: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu host startup, `/health` status/body và sanitized logs với connection/config state. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Host fails startup with missing setting/key validation; connection string, key and card secrets are not printed [Đối chiếu cho biến thể: startup=PaymentConnection missing; probe=GET /health database probe succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program required configuration, EnsureCreatedAsync, ImportLegacyDataAsync and /health endpoint. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. PAY-STARTUP-0004 — Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection missing; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | PAY-STARTUP-0004 |
| 3 | **Tên kiểm thử** | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=PaymentConnection missing; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment startup and health' khi 'Deployment configuration × database health state' bằng dữ liệu 'startup=PaymentConnection missing; probe=GET /health database probe fails or startup cannot reach database'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Condition=PaymentConnection missing; isolated configuration and SQL test instance |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set/omit Payment connection string và service key đúng TestData; start Payment host, request /health và capture sanitized logs. 3) Thực hiện chính xác: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: startup=PaymentConnection missing; probe=GET /health database probe fails or startup cannot reach database]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Condition=PaymentConnection missing; isolated configuration and SQL test instance; case input: startup=PaymentConnection missing; probe=GET /health database probe fails or startup cannot reach database; request data/action: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu host startup, `/health` status/body và sanitized logs với connection/config state. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Host fails startup with missing setting/key validation; connection string, key and card secrets are not printed [Đối chiếu cho biến thể: startup=PaymentConnection missing; probe=GET /health database probe fails or startup cannot reach database] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program required configuration, EnsureCreatedAsync, ImportLegacyDataAsync and /health endpoint. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. PAY-STARTUP-0005 — Khởi động dịch vụ & kiểm tra `/health` Payment — startup=LegacyConnection missing; probe=GET /health database probe succeeds [PAY-STARTUP-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | PAY-STARTUP-0005 |
| 3 | **Tên kiểm thử** | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=LegacyConnection missing; probe=GET /health database probe succeeds [PAY-STARTUP-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment startup and health' khi 'Deployment configuration × database health state' bằng dữ liệu 'startup=LegacyConnection missing; probe=GET /health database probe succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Condition=LegacyConnection missing; isolated configuration and SQL test instance |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set/omit Payment connection string và service key đúng TestData; start Payment host, request /health và capture sanitized logs. 3) Thực hiện chính xác: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: startup=LegacyConnection missing; probe=GET /health database probe succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Condition=LegacyConnection missing; isolated configuration and SQL test instance; case input: startup=LegacyConnection missing; probe=GET /health database probe succeeds; request data/action: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu host startup, `/health` status/body và sanitized logs với connection/config state. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Host fails startup with missing setting/key validation; connection string, key and card secrets are not printed [Đối chiếu cho biến thể: startup=LegacyConnection missing; probe=GET /health database probe succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program required configuration, EnsureCreatedAsync, ImportLegacyDataAsync and /health endpoint. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. PAY-STARTUP-0006 — Khởi động dịch vụ & kiểm tra `/health` Payment — startup=LegacyConnection missing; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | PAY-STARTUP-0006 |
| 3 | **Tên kiểm thử** | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=LegacyConnection missing; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment startup and health' khi 'Deployment configuration × database health state' bằng dữ liệu 'startup=LegacyConnection missing; probe=GET /health database probe fails or startup cannot reach database'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Condition=LegacyConnection missing; isolated configuration and SQL test instance |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set/omit Payment connection string và service key đúng TestData; start Payment host, request /health và capture sanitized logs. 3) Thực hiện chính xác: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: startup=LegacyConnection missing; probe=GET /health database probe fails or startup cannot reach database]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Condition=LegacyConnection missing; isolated configuration and SQL test instance; case input: startup=LegacyConnection missing; probe=GET /health database probe fails or startup cannot reach database; request data/action: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu host startup, `/health` status/body và sanitized logs với connection/config state. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Host fails startup with missing setting/key validation; connection string, key and card secrets are not printed [Đối chiếu cho biến thể: startup=LegacyConnection missing; probe=GET /health database probe fails or startup cannot reach database] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program required configuration, EnsureCreatedAsync, ImportLegacyDataAsync and /health endpoint. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. PAY-STARTUP-0007 — Khởi động dịch vụ & kiểm tra `/health` Payment — startup=JWT key missing or below minimum length; probe=GET /health database probe succeeds [PAY-STARTUP-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | PAY-STARTUP-0007 |
| 3 | **Tên kiểm thử** | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=JWT key missing or below minimum length; probe=GET /health database probe succeeds [PAY-STARTUP-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment startup and health' khi 'Deployment configuration × database health state' bằng dữ liệu 'startup=JWT key missing or below minimum length; probe=GET /health database probe succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Condition=JWT key missing or below minimum length; isolated configuration and SQL test instance |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set/omit Payment connection string và service key đúng TestData; start Payment host, request /health và capture sanitized logs. 3) Thực hiện chính xác: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: startup=JWT key missing or below minimum length; probe=GET /health database probe succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Condition=JWT key missing or below minimum length; isolated configuration and SQL test instance; case input: startup=JWT key missing or below minimum length; probe=GET /health database probe succeeds; request data/action: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu host startup, `/health` status/body và sanitized logs với connection/config state. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Host fails startup with missing setting/key validation; connection string, key and card secrets are not printed [Đối chiếu cho biến thể: startup=JWT key missing or below minimum length; probe=GET /health database probe succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program required configuration, EnsureCreatedAsync, ImportLegacyDataAsync and /health endpoint. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. PAY-STARTUP-0008 — Khởi động dịch vụ & kiểm tra `/health` Payment — startup=JWT key missing or below minimum length; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | PAY-STARTUP-0008 |
| 3 | **Tên kiểm thử** | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=JWT key missing or below minimum length; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment startup and health' khi 'Deployment configuration × database health state' bằng dữ liệu 'startup=JWT key missing or below minimum length; probe=GET /health database probe fails or startup cannot reach database'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Condition=JWT key missing or below minimum length; isolated configuration and SQL test instance |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set/omit Payment connection string và service key đúng TestData; start Payment host, request /health và capture sanitized logs. 3) Thực hiện chính xác: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: startup=JWT key missing or below minimum length; probe=GET /health database probe fails or startup cannot reach database]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Condition=JWT key missing or below minimum length; isolated configuration and SQL test instance; case input: startup=JWT key missing or below minimum length; probe=GET /health database probe fails or startup cannot reach database; request data/action: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu host startup, `/health` status/body và sanitized logs với connection/config state. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Host fails startup with missing setting/key validation; connection string, key and card secrets are not printed [Đối chiếu cho biến thể: startup=JWT key missing or below minimum length; probe=GET /health database probe fails or startup cannot reach database] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program required configuration, EnsureCreatedAsync, ImportLegacyDataAsync and /health endpoint. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. PAY-STARTUP-0009 — Khởi động dịch vụ & kiểm tra `/health` Payment — startup=Payment database unavailable after startup; probe=GET /health database probe succeeds [PAY-STARTUP-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | PAY-STARTUP-0009 |
| 3 | **Tên kiểm thử** | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=Payment database unavailable after startup; probe=GET /health database probe succeeds [PAY-STARTUP-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment startup and health' khi 'Deployment configuration × database health state' bằng dữ liệu 'startup=Payment database unavailable after startup; probe=GET /health database probe succeeds'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Condition=Payment database unavailable after startup; isolated configuration and SQL test instance |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set/omit Payment connection string và service key đúng TestData; start Payment host, request /health và capture sanitized logs. 3) Thực hiện chính xác: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: startup=Payment database unavailable after startup; probe=GET /health database probe succeeds]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Condition=Payment database unavailable after startup; isolated configuration and SQL test instance; case input: startup=Payment database unavailable after startup; probe=GET /health database probe succeeds; request data/action: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 503. Đối chiếu host startup, `/health` status/body và sanitized logs với connection/config state. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Health returns 503 when host is serving but database cannot connect; startup database/import failures are explicit and do not report healthy [Đối chiếu cho biến thể: startup=Payment database unavailable after startup; probe=GET /health database probe succeeds] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program required configuration, EnsureCreatedAsync, ImportLegacyDataAsync and /health endpoint. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. PAY-STARTUP-0010 — Khởi động dịch vụ & kiểm tra `/health` Payment — startup=Payment database unavailable after startup; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | PAY-STARTUP-0010 |
| 3 | **Tên kiểm thử** | Khởi động dịch vụ & kiểm tra `/health` Payment — startup=Payment database unavailable after startup; probe=GET /health database probe fails or startup cannot reach database [PAY-STARTUP-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Payment startup and health' khi 'Deployment configuration × database health state' bằng dữ liệu 'startup=Payment database unavailable after startup; probe=GET /health database probe fails or startup cannot reach database'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Payment; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Condition=Payment database unavailable after startup; isolated configuration and SQL test instance |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Set/omit Payment connection string và service key đúng TestData; start Payment host, request /health và capture sanitized logs. 3) Thực hiện chính xác: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: startup=Payment database unavailable after startup; probe=GET /health database probe fails or startup cannot reach database]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Condition=Payment database unavailable after startup; isolated configuration and SQL test instance; case input: startup=Payment database unavailable after startup; probe=GET /health database probe fails or startup cannot reach database; request data/action: GET /health; actor, headers and query/body from TestData; payment rows from 02b fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 503. Đối chiếu host startup, `/health` status/body và sanitized logs với connection/config state. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Health returns 503 when host is serving but database cannot connect; startup database/import failures are explicit and do not report healthy [Đối chiếu cho biến thể: startup=Payment database unavailable after startup; probe=GET /health database probe fails or startup cannot reach database] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program required configuration, EnsureCreatedAsync, ImportLegacyDataAsync and /health endpoint. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
