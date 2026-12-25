# NFR-PERF — Hiệu năng, Chịu tải k6 (`PERF-01..12`), Cache Redis Cold/Warm, Chống N+1 SQL & Ngân sách Bundle Gzip

- **Service / Miền kiểm thử:** `13-nfr` — Kiểm thử Phi Chức Năng Toàn Hệ Thống (Security · Performance · Resilience · Accessibility · Compatibility)
- **Thành phần & Công cụ liên quan:** `k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`, `check-initial-bundle.mjs`, `RedisCatalogCache`, `React.lazy`, EF Core `AsNoTracking` + `Math.Clamp(pageSize, 1, 50)`
- **Đặc tả SRS & Mã nguồn đối chiếu:** `srsdetails/files/04-srs-performance.md`, `tests/load-tests/*.js`, `tests/performance/check-initial-bundle.mjs`, `frontend/src/App.jsx`
- **Fixture & Cấu hình chuẩn:** Quy mô SRS-04 (5.000 users, 200 concurrent peak VUs, 5.000 recipes, 2.000 tips, 50.000 feedbacks), mục tiêu `p95 <= 500ms` đọc / `<= 800ms` ghi / `< 1%` lỗi, LCP `<= 2.5s`, bundle JS khởi đầu `<= 300 KB` (gate) / `<= 250 KB` (SRS).
- **Tổng số test case:** **60** (`Critical`: 21 · `Major`: 34 · `Minor`: 5)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường chuẩn hóa.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NFR-PERF-0001` | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0001] | Major | Untested |
| 2 | `NFR-PERF-0002` | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0002] | Major | Untested |
| 3 | `NFR-PERF-0003` | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0003] | Critical | Untested |
| 4 | `NFR-PERF-0004` | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0004] | Critical | Untested |
| 5 | `NFR-PERF-0005` | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0005] | Major | Untested |
| 6 | `NFR-PERF-0006` | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0006] | Major | Untested |
| 7 | `NFR-PERF-0007` | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0007] | Major | Untested |
| 8 | `NFR-PERF-0008` | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0008] | Major | Untested |
| 9 | `NFR-PERF-0009` | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0009] | Critical | Untested |
| 10 | `NFR-PERF-0010` | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0010] | Critical | Untested |
| 11 | `NFR-PERF-0011` | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0011] | Major | Untested |
| 12 | `NFR-PERF-0012` | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0012] | Major | Untested |
| 13 | `NFR-PERF-0013` | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0013] | Major | Untested |
| 14 | `NFR-PERF-0014` | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0014] | Major | Untested |
| 15 | `NFR-PERF-0015` | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0015] | Critical | Untested |
| 16 | `NFR-PERF-0016` | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0016] | Critical | Untested |
| 17 | `NFR-PERF-0017` | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0017] | Major | Untested |
| 18 | `NFR-PERF-0018` | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0018] | Major | Untested |
| 19 | `NFR-PERF-0019` | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0019] | Major | Untested |
| 20 | `NFR-PERF-0020` | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0020] | Major | Untested |
| 21 | `NFR-PERF-0021` | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0021] | Critical | Untested |
| 22 | `NFR-PERF-0022` | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0022] | Critical | Untested |
| 23 | `NFR-PERF-0023` | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0023] | Major | Untested |
| 24 | `NFR-PERF-0024` | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0024] | Major | Untested |
| 25 | `NFR-PERF-0025` | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0025] | Major | Untested |
| 26 | `NFR-PERF-0026` | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0026] | Major | Untested |
| 27 | `NFR-PERF-0027` | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0027] | Critical | Untested |
| 28 | `NFR-PERF-0028` | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0028] | Critical | Untested |
| 29 | `NFR-PERF-0029` | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0029] | Major | Untested |
| 30 | `NFR-PERF-0030` | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0030] | Major | Untested |
| 31 | `NFR-PERF-0031` | Hiệu năng API [GET /api/notifications/summary] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0031] | Major | Untested |
| 32 | `NFR-PERF-0032` | Hiệu năng API [GET /api/notifications/summary] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0032] | Major | Untested |
| 33 | `NFR-PERF-0033` | Hiệu năng API [GET /api/notifications/summary] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0033] | Critical | Untested |
| 34 | `NFR-PERF-0034` | Hiệu năng API [GET /api/notifications/summary] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0034] | Critical | Untested |
| 35 | `NFR-PERF-0035` | Hiệu năng API [GET /api/notifications/summary] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0035] | Major | Untested |
| 36 | `NFR-PERF-0036` | Hiệu năng API [GET /api/notifications/summary] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0036] | Major | Untested |
| 37 | `NFR-PERF-0037` | PERF-02 API Ghi Tạo Công thức (`POST /api/recipes`) dưới tải 50–200 VUs hỗn hợp (80% đọc / 20% ghi) [NFR-PERF-0037] | Critical | Untested |
| 38 | `NFR-PERF-0038` | PERF-02 API Ghi Gửi Đánh giá (`POST /api/feedbacks` — `PERF-04/06` trong `k6-workbook-performance.js`) [NFR-PERF-0038] | Critical | Untested |
| 39 | `NFR-PERF-0039` | PERF-02 API Ghi Nộp bài & Bình chọn cuộc thi (`POST /api/contests/{id}/entries` & `/vote`) [NFR-PERF-0039] | Major | Untested |
| 40 | `NFR-PERF-0040` | PERF-03 Hiệu năng Đăng nhập BCrypt (`POST /api/auth/login` — `PERF_CASE=PERF-03`) [NFR-PERF-0040] | Critical | Untested |
| 41 | `NFR-PERF-0041` | PERF-04 Hiệu năng Thanh toán & Kích hoạt Gói (`POST /api/auth/register` & `/api/users/subscription/renew`) [NFR-PERF-0041] | Critical | Untested |
| 42 | `NFR-PERF-0042` | PERF-05 Tìm kiếm Công thức trên tập 5.000 Recipes & 2.000 Tips (`GET /api/recipes?search=risotto&page=1&pageSize=12`) [NFR-PERF-0042] | Critical | Untested |
| 43 | `NFR-PERF-0043` | Stress Ramp Test (`k6-stress-test.js`): Tăng bậc thang từ 100 -> 300 -> 600 VUs để xác định điểm bão hòa (Saturation Point) [NFR-PERF-0043] | Major | Untested |
| 44 | `NFR-PERF-0044` | Spike Test (`k6-spike-test.js`): Đột biến 0 -> 300 VUs trong 10 giây ngay thời điểm Admin công bố Winner cuộc thi [NFR-PERF-0044] | Critical | Untested |
| 45 | `NFR-PERF-0045` | Soak / Endurance Test (50 VUs liên tục trong 4 giờ): Kiểm tra rò rỉ bộ nhớ (Memory Leak), kết nối SQL, kênh RabbitMQ và Socket SignalR [NFR-PERF-0045] | Major | Untested |
| 46 | `NFR-PERF-0046` | PERF-09 Chốt chặn Phân trang Bắt buộc (`Math.Clamp(pageSize, 1, 50)`): Thử yêu cầu `pageSize=10000` hoặc `pageSize=-5` [NFR-PERF-0046] | Critical | Untested |
| 47 | `NFR-PERF-0047` | PERF-12 Kiểm toán Truy vấn EF Core: Không có lỗi N+1 Query, bắt buộc dùng `.AsNoTracking()` và `.Select()` DTO projection cho danh sách [NFR-PERF-0047] | Critical | Untested |
| 48 | `NFR-PERF-0048` | PERF-07 Kiểm tra Ngân sách Bundle JS Khởi đầu bằng `tests/performance/check-initial-bundle.mjs` (Gate 300 KB vs Mục tiêu SRS 250 KB gzip) [NFR-PERF-0048] | Critical | Untested |
| 49 | `NFR-PERF-0049` | PERF-07 Tải lười theo Route (`React.lazy` trong `App.jsx`): Mở `/` hoặc `/login` không tải trước mã nguồn nặng của `AdminDashboardPage` [NFR-PERF-0049] | Major | Untested |
| 50 | `NFR-PERF-0050` | PERF-06 Core Web Vitals — Largest Contentful Paint (LCP <= 2.5s) trên Trang chủ `/`, `/recipes` và `/recipes/501` dưới mạng Fast 4G [NFR-PERF-0050] | Major | Untested |
| 51 | `NFR-PERF-0051` | Core Web Vitals — Cumulative Layout Shift (`CLS < 0.1`): Skeleton loaders (`CulinarySkeleton`, `RecipeDetailSkeleton`) giữ khung ổn định [NFR-PERF-0051] | Major | Untested |
| 52 | `NFR-PERF-0052` | Core Web Vitals — Interaction to Next Paint (`INP <= 200ms`): Gõ tìm kiếm, chuyển tab lọc và mở modal trên danh sách dài [NFR-PERF-0052] | Minor | Untested |
| 53 | `NFR-PERF-0053` | PERF-08 Tối ưu Hóa Hình ảnh: Định dạng hiện đại (WebP), kích thước hợp lý và lazy-loading cho lưới thẻ bên dưới màn hình đầu [NFR-PERF-0053] | Minor | Untested |
| 54 | `NFR-PERF-0054` | Hiệu năng Nén Phản hồi HTTP (`Gzip` / `Brotli`) cho payload JSON danh sách và tài nguyên tĩnh qua Nginx & Gateway [NFR-PERF-0054] | Minor | Untested |
| 55 | `NFR-PERF-0055` | Hiệu năng Enrichment Song song `withCommunityShareCounts` trên `api.js`: Timeout cứng `5000ms` không kéo chậm toàn trang khi Community trễ [NFR-PERF-0055] | Major | Untested |
| 56 | `NFR-PERF-0056` | Hiệu năng Worker Outbox RabbitMQ (`RabbitMqOutboxPublisherBase`): Quét theo lô có giới hạn (batching) không khóa bảng giao dịch chính [NFR-PERF-0056] | Major | Untested |
| 57 | `NFR-PERF-0057` | Hiệu năng Fanout Thông báo (`ProcessContestCreatedAsync` / `ProcessRecipePublishedAsync`) tới 5.000 thuê bao Active [NFR-PERF-0057] | Major | Untested |
| 58 | `NFR-PERF-0058` | Hiệu năng Kết nối Đồng thời SignalR (`/hub/notifications` & `/hub/contests` với 200 WebSocket clients) [NFR-PERF-0058] | Major | Untested |
| 59 | `NFR-PERF-0059` | Hiệu năng Khởi động & Healthcheck toàn Stack Compose (`start_period <= 45s`) [NFR-PERF-0059] | Minor | Untested |
| 60 | `NFR-PERF-0060` | Hiệu năng Xuất & Đọc Sổ Kiểm thử Lớn (12.460 dòng CSV/XLSX QA Tooling) [NFR-PERF-0060] | Minor | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NFR-PERF-0001 — Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0001 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0001] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách công thức phân trang (Catalog) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m, Redis cache đã làm ấm' và chạy k6 hướng vào `GET /api/recipes/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách công thức phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/recipes/paged?page=1&pageSize=12'; workload='10 VUs, 1m, Redis cache đã làm ấm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/recipes/paged?page=1&pageSize=12` (Danh sách công thức phân trang (Catalog)): p95 <= 200ms, tỷ lệ lỗi 5xx = 0%; thông lượng ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 2. NFR-PERF-0002 — Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0002 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0002] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách công thức phân trang (Catalog) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m ngay sau khi xóa sạch Redis' và chạy k6 hướng vào `GET /api/recipes/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách công thức phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/recipes/paged?page=1&pageSize=12'; workload='10 VUs, 1m ngay sau khi xóa sạch Redis' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/recipes/paged?page=1&pageSize=12` (Danh sách công thức phân trang (Catalog)): p95 <= 400ms, tỷ lệ lỗi = 0%; đo rõ chênh lệch miss đầu tiên vs hit tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 3. NFR-PERF-0003 — Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0003 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0003] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách công thức phân trang (Catalog) qua YARP Gateway theo kịch bản 'Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' và chạy k6 hướng vào `GET /api/recipes/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách công thức phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/recipes/paged?page=1&pageSize=12'; workload='Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/recipes/paged?page=1&pageSize=12` (Danh sách công thức phân trang (Catalog)): Đạt mục tiêu SRS `PERF-01` & `PERF-10`: `p95 <= 500ms`, tỷ lệ lỗi `< 1%`, CPU `< 70%`, RAM `< 75%` (`PERF-11`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 4. NFR-PERF-0004 — Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0004 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0004] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách công thức phân trang (Catalog) qua YARP Gateway theo kịch bản 'Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' và chạy k6 hướng vào `GET /api/recipes/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách công thức phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/recipes/paged?page=1&pageSize=12'; workload='Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/recipes/paged?page=1&pageSize=12` (Danh sách công thức phân trang (Catalog)): Lượt đầu tiên đọc SQL nạp lại cache không gây bão lỗi 5xx (`error rate < 1%`); `second_lookup_duration_ms` giảm sâu nhờ Redis. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 5. NFR-PERF-0005 — Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0005 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0005] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách công thức phân trang (Catalog) qua YARP Gateway theo kịch bản 'Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' và chạy k6 hướng vào `GET /api/recipes/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách công thức phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/recipes/paged?page=1&pageSize=12'; workload='50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/recipes/paged?page=1&pageSize=12` (Danh sách công thức phân trang (Catalog)): Truy vấn `OFFSET/FETCH` có index giữ `p95 <= 500ms`, không quét toàn bảng (Full Table Scan). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 6. NFR-PERF-0006 — Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0006 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/recipes/paged?page=1&pageSize=12] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0006] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách công thức phân trang (Catalog) qua YARP Gateway theo kịch bản 'Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Tăng vọt 300 VUs trong 10s rồi hạ về 0' và chạy k6 hướng vào `GET /api/recipes/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách công thức phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/recipes/paged?page=1&pageSize=12'; workload='Tăng vọt 300 VUs trong 10s rồi hạ về 0' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/recipes/paged?page=1&pageSize=12` (Danh sách công thức phân trang (Catalog)): Tỷ lệ lỗi `< 2%`, không nghẽn cổng YARP Gateway `:8000` và tự hồi phục độ trễ ngay sau đỉnh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 7. NFR-PERF-0007 — Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0007 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0007] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách mẹo nấu ăn phân trang (Catalog) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m, Redis cache đã làm ấm' và chạy k6 hướng vào `GET /api/tips/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách mẹo nấu ăn phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/tips/paged?page=1&pageSize=12'; workload='10 VUs, 1m, Redis cache đã làm ấm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/tips/paged?page=1&pageSize=12` (Danh sách mẹo nấu ăn phân trang (Catalog)): p95 <= 200ms, tỷ lệ lỗi 5xx = 0%; thông lượng ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 8. NFR-PERF-0008 — Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0008 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0008] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách mẹo nấu ăn phân trang (Catalog) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m ngay sau khi xóa sạch Redis' và chạy k6 hướng vào `GET /api/tips/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách mẹo nấu ăn phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/tips/paged?page=1&pageSize=12'; workload='10 VUs, 1m ngay sau khi xóa sạch Redis' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/tips/paged?page=1&pageSize=12` (Danh sách mẹo nấu ăn phân trang (Catalog)): p95 <= 400ms, tỷ lệ lỗi = 0%; đo rõ chênh lệch miss đầu tiên vs hit tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 9. NFR-PERF-0009 — Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0009 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0009] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách mẹo nấu ăn phân trang (Catalog) qua YARP Gateway theo kịch bản 'Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' và chạy k6 hướng vào `GET /api/tips/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách mẹo nấu ăn phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/tips/paged?page=1&pageSize=12'; workload='Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/tips/paged?page=1&pageSize=12` (Danh sách mẹo nấu ăn phân trang (Catalog)): Đạt mục tiêu SRS `PERF-01` & `PERF-10`: `p95 <= 500ms`, tỷ lệ lỗi `< 1%`, CPU `< 70%`, RAM `< 75%` (`PERF-11`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 10. NFR-PERF-0010 — Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0010 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0010] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách mẹo nấu ăn phân trang (Catalog) qua YARP Gateway theo kịch bản 'Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' và chạy k6 hướng vào `GET /api/tips/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách mẹo nấu ăn phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/tips/paged?page=1&pageSize=12'; workload='Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/tips/paged?page=1&pageSize=12` (Danh sách mẹo nấu ăn phân trang (Catalog)): Lượt đầu tiên đọc SQL nạp lại cache không gây bão lỗi 5xx (`error rate < 1%`); `second_lookup_duration_ms` giảm sâu nhờ Redis. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 11. NFR-PERF-0011 — Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0011 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0011] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách mẹo nấu ăn phân trang (Catalog) qua YARP Gateway theo kịch bản 'Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' và chạy k6 hướng vào `GET /api/tips/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách mẹo nấu ăn phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/tips/paged?page=1&pageSize=12'; workload='50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/tips/paged?page=1&pageSize=12` (Danh sách mẹo nấu ăn phân trang (Catalog)): Truy vấn `OFFSET/FETCH` có index giữ `p95 <= 500ms`, không quét toàn bảng (Full Table Scan). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 12. NFR-PERF-0012 — Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0012 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/tips/paged?page=1&pageSize=12] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0012] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách mẹo nấu ăn phân trang (Catalog) qua YARP Gateway theo kịch bản 'Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Tăng vọt 300 VUs trong 10s rồi hạ về 0' và chạy k6 hướng vào `GET /api/tips/paged?page=1&pageSize=12`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách mẹo nấu ăn phân trang (Catalog). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/tips/paged?page=1&pageSize=12'; workload='Tăng vọt 300 VUs trong 10s rồi hạ về 0' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/tips/paged?page=1&pageSize=12` (Danh sách mẹo nấu ăn phân trang (Catalog)): Tỷ lệ lỗi `< 2%`, không nghẽn cổng YARP Gateway `:8000` và tự hồi phục độ trễ ngay sau đỉnh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 13. NFR-PERF-0013 — Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0013 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0013] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách cuộc thi phân trang (Contest) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m, Redis cache đã làm ấm' và chạy k6 hướng vào `GET /api/contests/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách cuộc thi phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/contests/paged?page=1&pageSize=10'; workload='10 VUs, 1m, Redis cache đã làm ấm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/contests/paged?page=1&pageSize=10` (Danh sách cuộc thi phân trang (Contest)): p95 <= 200ms, tỷ lệ lỗi 5xx = 0%; thông lượng ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 14. NFR-PERF-0014 — Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0014 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0014] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách cuộc thi phân trang (Contest) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m ngay sau khi xóa sạch Redis' và chạy k6 hướng vào `GET /api/contests/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách cuộc thi phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/contests/paged?page=1&pageSize=10'; workload='10 VUs, 1m ngay sau khi xóa sạch Redis' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/contests/paged?page=1&pageSize=10` (Danh sách cuộc thi phân trang (Contest)): p95 <= 400ms, tỷ lệ lỗi = 0%; đo rõ chênh lệch miss đầu tiên vs hit tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 15. NFR-PERF-0015 — Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0015 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0015] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách cuộc thi phân trang (Contest) qua YARP Gateway theo kịch bản 'Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' và chạy k6 hướng vào `GET /api/contests/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách cuộc thi phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/contests/paged?page=1&pageSize=10'; workload='Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/contests/paged?page=1&pageSize=10` (Danh sách cuộc thi phân trang (Contest)): Đạt mục tiêu SRS `PERF-01` & `PERF-10`: `p95 <= 500ms`, tỷ lệ lỗi `< 1%`, CPU `< 70%`, RAM `< 75%` (`PERF-11`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 16. NFR-PERF-0016 — Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0016 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0016] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách cuộc thi phân trang (Contest) qua YARP Gateway theo kịch bản 'Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' và chạy k6 hướng vào `GET /api/contests/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách cuộc thi phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/contests/paged?page=1&pageSize=10'; workload='Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/contests/paged?page=1&pageSize=10` (Danh sách cuộc thi phân trang (Contest)): Lượt đầu tiên đọc SQL nạp lại cache không gây bão lỗi 5xx (`error rate < 1%`); `second_lookup_duration_ms` giảm sâu nhờ Redis. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 17. NFR-PERF-0017 — Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0017 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0017] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách cuộc thi phân trang (Contest) qua YARP Gateway theo kịch bản 'Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' và chạy k6 hướng vào `GET /api/contests/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách cuộc thi phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/contests/paged?page=1&pageSize=10'; workload='50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/contests/paged?page=1&pageSize=10` (Danh sách cuộc thi phân trang (Contest)): Truy vấn `OFFSET/FETCH` có index giữ `p95 <= 500ms`, không quét toàn bảng (Full Table Scan). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 18. NFR-PERF-0018 — Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0018 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/contests/paged?page=1&pageSize=10] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0018] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách cuộc thi phân trang (Contest) qua YARP Gateway theo kịch bản 'Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Tăng vọt 300 VUs trong 10s rồi hạ về 0' và chạy k6 hướng vào `GET /api/contests/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách cuộc thi phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/contests/paged?page=1&pageSize=10'; workload='Tăng vọt 300 VUs trong 10s rồi hạ về 0' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/contests/paged?page=1&pageSize=10` (Danh sách cuộc thi phân trang (Contest)): Tỷ lệ lỗi `< 2%`, không nghẽn cổng YARP Gateway `:8000` và tự hồi phục độ trễ ngay sau đỉnh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 19. NFR-PERF-0019 — Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0019 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0019] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách thông báo vinh danh phân trang (Contest) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m, Redis cache đã làm ấm' và chạy k6 hướng vào `GET /api/announcements/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách thông báo vinh danh phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/announcements/paged?page=1&pageSize=10'; workload='10 VUs, 1m, Redis cache đã làm ấm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/announcements/paged?page=1&pageSize=10` (Danh sách thông báo vinh danh phân trang (Contest)): p95 <= 200ms, tỷ lệ lỗi 5xx = 0%; thông lượng ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 20. NFR-PERF-0020 — Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0020 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0020] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách thông báo vinh danh phân trang (Contest) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m ngay sau khi xóa sạch Redis' và chạy k6 hướng vào `GET /api/announcements/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách thông báo vinh danh phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/announcements/paged?page=1&pageSize=10'; workload='10 VUs, 1m ngay sau khi xóa sạch Redis' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/announcements/paged?page=1&pageSize=10` (Danh sách thông báo vinh danh phân trang (Contest)): p95 <= 400ms, tỷ lệ lỗi = 0%; đo rõ chênh lệch miss đầu tiên vs hit tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 21. NFR-PERF-0021 — Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0021 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0021] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách thông báo vinh danh phân trang (Contest) qua YARP Gateway theo kịch bản 'Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' và chạy k6 hướng vào `GET /api/announcements/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách thông báo vinh danh phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/announcements/paged?page=1&pageSize=10'; workload='Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/announcements/paged?page=1&pageSize=10` (Danh sách thông báo vinh danh phân trang (Contest)): Đạt mục tiêu SRS `PERF-01` & `PERF-10`: `p95 <= 500ms`, tỷ lệ lỗi `< 1%`, CPU `< 70%`, RAM `< 75%` (`PERF-11`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 22. NFR-PERF-0022 — Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0022 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0022] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách thông báo vinh danh phân trang (Contest) qua YARP Gateway theo kịch bản 'Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' và chạy k6 hướng vào `GET /api/announcements/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách thông báo vinh danh phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/announcements/paged?page=1&pageSize=10'; workload='Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/announcements/paged?page=1&pageSize=10` (Danh sách thông báo vinh danh phân trang (Contest)): Lượt đầu tiên đọc SQL nạp lại cache không gây bão lỗi 5xx (`error rate < 1%`); `second_lookup_duration_ms` giảm sâu nhờ Redis. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 23. NFR-PERF-0023 — Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0023 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0023] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách thông báo vinh danh phân trang (Contest) qua YARP Gateway theo kịch bản 'Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' và chạy k6 hướng vào `GET /api/announcements/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách thông báo vinh danh phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/announcements/paged?page=1&pageSize=10'; workload='50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/announcements/paged?page=1&pageSize=10` (Danh sách thông báo vinh danh phân trang (Contest)): Truy vấn `OFFSET/FETCH` có index giữ `p95 <= 500ms`, không quét toàn bảng (Full Table Scan). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 24. NFR-PERF-0024 — Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0024 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/announcements/paged?page=1&pageSize=10] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0024] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách thông báo vinh danh phân trang (Contest) qua YARP Gateway theo kịch bản 'Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Tăng vọt 300 VUs trong 10s rồi hạ về 0' và chạy k6 hướng vào `GET /api/announcements/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách thông báo vinh danh phân trang (Contest). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/announcements/paged?page=1&pageSize=10'; workload='Tăng vọt 300 VUs trong 10s rồi hạ về 0' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/announcements/paged?page=1&pageSize=10` (Danh sách thông báo vinh danh phân trang (Contest)): Tỷ lệ lỗi `< 2%`, không nghẽn cổng YARP Gateway `:8000` và tự hồi phục độ trễ ngay sau đỉnh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 25. NFR-PERF-0025 — Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0025 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0025] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách phản hồi cộng đồng phân trang (Community) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m, Redis cache đã làm ấm' và chạy k6 hướng vào `GET /api/feedbacks/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách phản hồi cộng đồng phân trang (Community). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/feedbacks/paged?page=1&pageSize=10'; workload='10 VUs, 1m, Redis cache đã làm ấm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/feedbacks/paged?page=1&pageSize=10` (Danh sách phản hồi cộng đồng phân trang (Community)): p95 <= 200ms, tỷ lệ lỗi 5xx = 0%; thông lượng ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 26. NFR-PERF-0026 — Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0026 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0026] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách phản hồi cộng đồng phân trang (Community) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m ngay sau khi xóa sạch Redis' và chạy k6 hướng vào `GET /api/feedbacks/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách phản hồi cộng đồng phân trang (Community). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/feedbacks/paged?page=1&pageSize=10'; workload='10 VUs, 1m ngay sau khi xóa sạch Redis' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/feedbacks/paged?page=1&pageSize=10` (Danh sách phản hồi cộng đồng phân trang (Community)): p95 <= 400ms, tỷ lệ lỗi = 0%; đo rõ chênh lệch miss đầu tiên vs hit tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 27. NFR-PERF-0027 — Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0027 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0027] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách phản hồi cộng đồng phân trang (Community) qua YARP Gateway theo kịch bản 'Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' và chạy k6 hướng vào `GET /api/feedbacks/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách phản hồi cộng đồng phân trang (Community). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/feedbacks/paged?page=1&pageSize=10'; workload='Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/feedbacks/paged?page=1&pageSize=10` (Danh sách phản hồi cộng đồng phân trang (Community)): Đạt mục tiêu SRS `PERF-01` & `PERF-10`: `p95 <= 500ms`, tỷ lệ lỗi `< 1%`, CPU `< 70%`, RAM `< 75%` (`PERF-11`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 28. NFR-PERF-0028 — Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0028 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0028] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách phản hồi cộng đồng phân trang (Community) qua YARP Gateway theo kịch bản 'Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' và chạy k6 hướng vào `GET /api/feedbacks/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách phản hồi cộng đồng phân trang (Community). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/feedbacks/paged?page=1&pageSize=10'; workload='Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/feedbacks/paged?page=1&pageSize=10` (Danh sách phản hồi cộng đồng phân trang (Community)): Lượt đầu tiên đọc SQL nạp lại cache không gây bão lỗi 5xx (`error rate < 1%`); `second_lookup_duration_ms` giảm sâu nhờ Redis. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 29. NFR-PERF-0029 — Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0029 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0029] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách phản hồi cộng đồng phân trang (Community) qua YARP Gateway theo kịch bản 'Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' và chạy k6 hướng vào `GET /api/feedbacks/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách phản hồi cộng đồng phân trang (Community). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/feedbacks/paged?page=1&pageSize=10'; workload='50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/feedbacks/paged?page=1&pageSize=10` (Danh sách phản hồi cộng đồng phân trang (Community)): Truy vấn `OFFSET/FETCH` có index giữ `p95 <= 500ms`, không quét toàn bảng (Full Table Scan). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 30. NFR-PERF-0030 — Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0030 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/feedbacks/paged?page=1&pageSize=10] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0030] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Danh sách phản hồi cộng đồng phân trang (Community) qua YARP Gateway theo kịch bản 'Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Tăng vọt 300 VUs trong 10s rồi hạ về 0' và chạy k6 hướng vào `GET /api/feedbacks/paged?page=1&pageSize=10`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Danh sách phản hồi cộng đồng phân trang (Community). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/feedbacks/paged?page=1&pageSize=10'; workload='Tăng vọt 300 VUs trong 10s rồi hạ về 0' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/feedbacks/paged?page=1&pageSize=10` (Danh sách phản hồi cộng đồng phân trang (Community)): Tỷ lệ lỗi `< 2%`, không nghẽn cổng YARP Gateway `:8000` và tự hồi phục độ trễ ngay sau đỉnh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 31. NFR-PERF-0031 — Hiệu năng API [GET /api/notifications/summary] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0031 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/notifications/summary] — Smoke Baseline (10 VUs · 1 phút) — Redis Warm [NFR-PERF-0031] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Tóm tắt hộp thư thông báo người dùng (Notification) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m, Redis cache đã làm ấm' và chạy k6 hướng vào `GET /api/notifications/summary`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Tóm tắt hộp thư thông báo người dùng (Notification). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/notifications/summary'; workload='10 VUs, 1m, Redis cache đã làm ấm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/notifications/summary` (Tóm tắt hộp thư thông báo người dùng (Notification)): p95 <= 200ms, tỷ lệ lỗi 5xx = 0%; thông lượng ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 32. NFR-PERF-0032 — Hiệu năng API [GET /api/notifications/summary] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0032 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/notifications/summary] — Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`) [NFR-PERF-0032] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Tóm tắt hộp thư thông báo người dùng (Notification) qua YARP Gateway theo kịch bản 'Smoke Baseline (10 VUs · 1 phút) — Redis Cold (`FLUSHDB`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '10 VUs, 1m ngay sau khi xóa sạch Redis' và chạy k6 hướng vào `GET /api/notifications/summary`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Tóm tắt hộp thư thông báo người dùng (Notification). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/notifications/summary'; workload='10 VUs, 1m ngay sau khi xóa sạch Redis' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/notifications/summary` (Tóm tắt hộp thư thông báo người dùng (Notification)): p95 <= 400ms, tỷ lệ lỗi = 0%; đo rõ chênh lệch miss đầu tiên vs hit tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 33. NFR-PERF-0033 — Hiệu năng API [GET /api/notifications/summary] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0033 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/notifications/summary] — Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm [NFR-PERF-0033] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Tóm tắt hộp thư thông báo người dùng (Notification) qua YARP Gateway theo kịch bản 'Standard Peak Load PERF-01/10 (200 VUs · 15 phút theo `k6-load-test.js`) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' và chạy k6 hướng vào `GET /api/notifications/summary`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Tóm tắt hộp thư thông báo người dùng (Notification). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/notifications/summary'; workload='Ramp 50->200 VUs trong 15m (`k6-load-test.js`), Redis Warm' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/notifications/summary` (Tóm tắt hộp thư thông báo người dùng (Notification)): Đạt mục tiêu SRS `PERF-01` & `PERF-10`: `p95 <= 500ms`, tỷ lệ lỗi `< 1%`, CPU `< 70%`, RAM `< 75%` (`PERF-11`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 34. NFR-PERF-0034 — Hiệu năng API [GET /api/notifications/summary] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0034 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/notifications/summary] — Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`) [NFR-PERF-0034] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Tóm tắt hộp thư thông báo người dùng (Notification) qua YARP Gateway theo kịch bản 'Cold Cache Stampede (50 VUs đồng thời ngay sau `FLUSHDB` theo `k6-workbook-performance.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' và chạy k6 hướng vào `GET /api/notifications/summary`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Tóm tắt hộp thư thông báo người dùng (Notification). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/notifications/summary'; workload='Xóa sạch Redis rồi bắn đồng thời 50 VUs trong 4m' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/notifications/summary` (Tóm tắt hộp thư thông báo người dùng (Notification)): Lượt đầu tiên đọc SQL nạp lại cache không gây bão lỗi 5xx (`error rate < 1%`); `second_lookup_duration_ms` giảm sâu nhờ Redis. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 35. NFR-PERF-0035 — Hiệu năng API [GET /api/notifications/summary] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0035 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/notifications/summary] — Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm [NFR-PERF-0035] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Tóm tắt hộp thư thông báo người dùng (Notification) qua YARP Gateway theo kịch bản 'Deep Pagination Offset (Trang sâu `page=100, pageSize=50` trên tập dữ liệu lớn) — Redis Warm'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload '50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' và chạy k6 hướng vào `GET /api/notifications/summary`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Tóm tắt hộp thư thông báo người dùng (Notification). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/notifications/summary'; workload='50 VUs truy vấn trang sâu & kích thước tối đa 50 bản ghi' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/notifications/summary` (Tóm tắt hộp thư thông báo người dùng (Notification)): Truy vấn `OFFSET/FETCH` có index giữ `p95 <= 500ms`, không quét toàn bảng (Full Table Scan). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 36. NFR-PERF-0036 — Hiệu năng API [GET /api/notifications/summary] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0036 |
| 3 | **Tên kiểm thử** | Hiệu năng API [GET /api/notifications/summary] — Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`) [NFR-PERF-0036] |
| 4 | **Mô tả kiểm thử** | Đo kiểm hiệu năng Tóm tắt hộp thư thông báo người dùng (Notification) qua YARP Gateway theo kịch bản 'Burst Spike Đọc Đột Biến (0 -> 300 VUs trong 10 giây theo `k6-spike-test.js`)'. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo tập dữ liệu chuẩn SRS-04 (5.000 recipes, 2.000 tips, 50.000 feedbacks).<br>2. Thiết lập workload 'Tăng vọt 300 VUs trong 10s rồi hạ về 0' và chạy k6 hướng vào `GET /api/notifications/summary`.<br>3. Thu thập p50/p95/p99, RPS, tỷ lệ lỗi và tài nguyên container của Tóm tắt hộp thư thông báo người dùng (Notification). |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/notifications/summary'; workload='Tăng vọt 300 VUs trong 10s rồi hạ về 0' |
| 8 | **Kết quả mong đợi** | Trên endpoint `GET /api/notifications/summary` (Tóm tắt hộp thư thông báo người dùng (Notification)): Tỷ lệ lỗi `< 2%`, không nghẽn cổng YARP Gateway `:8000` và tự hồi phục độ trễ ngay sau đỉnh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 37. NFR-PERF-0037 — PERF-02 API Ghi Tạo Công thức (`POST /api/recipes`) dưới tải 50–200 VUs hỗn hợp (80% đọc / 20% ghi) [NFR-PERF-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0037 |
| 3 | **Tên kiểm thử** | PERF-02 API Ghi Tạo Công thức (`POST /api/recipes`) dưới tải 50–200 VUs hỗn hợp (80% đọc / 20% ghi) [NFR-PERF-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-02 API Ghi Tạo Công thức (`POST /api/recipes`) dưới tải 50–200 VUs hỗn hợp (80% đọc / 20% ghi). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-02 API Ghi Tạo Công thức (`POST /api/recipes`) dưới tải 50–200 VUs hỗn hợp (80% đọc / 20% ghi)'.<br>2. Thực thi workload (k6 mixed read/write workload) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | k6 mixed read/write workload |
| 8 | **Kết quả mong đợi** | `p95 <= 800ms`, tỷ lệ lỗi `< 1%`, xóa cache Redis không làm nghẽn luồng đọc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 38. NFR-PERF-0038 — PERF-02 API Ghi Gửi Đánh giá (`POST /api/feedbacks` — `PERF-04/06` trong `k6-workbook-performance.js`) [NFR-PERF-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0038 |
| 3 | **Tên kiểm thử** | PERF-02 API Ghi Gửi Đánh giá (`POST /api/feedbacks` — `PERF-04/06` trong `k6-workbook-performance.js`) [NFR-PERF-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-02 API Ghi Gửi Đánh giá (`POST /api/feedbacks` — `PERF-04/06` trong `k6-workbook-performance.js`). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-02 API Ghi Gửi Đánh giá (`POST /api/feedbacks` — `PERF-04/06` trong `k6-workbook-performance.js`)'.<br>2. Thực thi workload (`PERF_CASE=PERF-04` & `PERF-06` (100 VUs, 10 phút)) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | `PERF_CASE=PERF-04` & `PERF-06` (100 VUs, 10 phút) |
| 8 | **Kết quả mong đợi** | `p95 <= 800ms`, lỗi `< 1%`, bảng `CommunityOutboxMessages` thoát hàng đều không ứ đọng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 39. NFR-PERF-0039 — PERF-02 API Ghi Nộp bài & Bình chọn cuộc thi (`POST /api/contests/{id}/entries` & `/vote`) [NFR-PERF-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0039 |
| 3 | **Tên kiểm thử** | PERF-02 API Ghi Nộp bài & Bình chọn cuộc thi (`POST /api/contests/{id}/entries` & `/vote`) [NFR-PERF-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-02 API Ghi Nộp bài & Bình chọn cuộc thi (`POST /api/contests/{id}/entries` & `/vote`). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-02 API Ghi Nộp bài & Bình chọn cuộc thi (`POST /api/contests/{id}/entries` & `/vote`)'.<br>2. Thực thi workload (50 VUs gửi bài và bình chọn đồng thời) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | 50 VUs gửi bài và bình chọn đồng thời |
| 8 | **Kết quả mong đợi** | `p95 <= 800ms`; `RedisVoteGuard` xử lý nguyên tử trong `< 10ms` không khóa bảng SQL lâu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 40. NFR-PERF-0040 — PERF-03 Hiệu năng Đăng nhập BCrypt (`POST /api/auth/login` — `PERF_CASE=PERF-03`) [NFR-PERF-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0040 |
| 3 | **Tên kiểm thử** | PERF-03 Hiệu năng Đăng nhập BCrypt (`POST /api/auth/login` — `PERF_CASE=PERF-03`) [NFR-PERF-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-03 Hiệu năng Đăng nhập BCrypt (`POST /api/auth/login` — `PERF_CASE=PERF-03`). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-03 Hiệu năng Đăng nhập BCrypt (`POST /api/auth/login` — `PERF_CASE=PERF-03`)'.<br>2. Thực thi workload (50 VUs đăng nhập song song qua Gateway) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | 50 VUs đăng nhập song song qua Gateway |
| 8 | **Kết quả mong đợi** | Đạt ngưỡng SRS `PERF-03`: `p95 <= 700ms` (hoặc ngưỡng workbook `<= 1000ms`), CPU Identity service không bão hòa 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 41. NFR-PERF-0041 — PERF-04 Hiệu năng Thanh toán & Kích hoạt Gói (`POST /api/auth/register` & `/api/users/subscription/renew`) [NFR-PERF-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0041 |
| 3 | **Tên kiểm thử** | PERF-04 Hiệu năng Thanh toán & Kích hoạt Gói (`POST /api/auth/register` & `/api/users/subscription/renew`) [NFR-PERF-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-04 Hiệu năng Thanh toán & Kích hoạt Gói (`POST /api/auth/register` & `/api/users/subscription/renew`). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-04 Hiệu năng Thanh toán & Kích hoạt Gói (`POST /api/auth/register` & `/api/users/subscription/renew`)'.<br>2. Thực thi workload (Luồng Identity -> Billing -> Payment sandbox (`PERF_CASE=PERF-05`)) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Luồng Identity -> Billing -> Payment sandbox (`PERF_CASE=PERF-05`) |
| 8 | **Kết quả mong đợi** | Tổng thời gian xử lý nội bộ xuyên 3 service `<= 2.000ms` (`PERF-04`), không timeout giao dịch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 42. NFR-PERF-0042 — PERF-05 Tìm kiếm Công thức trên tập 5.000 Recipes & 2.000 Tips (`GET /api/recipes?search=risotto&page=1&pageSize=12`) [NFR-PERF-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0042 |
| 3 | **Tên kiểm thử** | PERF-05 Tìm kiếm Công thức trên tập 5.000 Recipes & 2.000 Tips (`GET /api/recipes?search=risotto&page=1&pageSize=12`) [NFR-PERF-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-05 Tìm kiếm Công thức trên tập 5.000 Recipes & 2.000 Tips (`GET /api/recipes?search=risotto&page=1&pageSize=12`). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-05 Tìm kiếm Công thức trên tập 5.000 Recipes & 2.000 Tips (`GET /api/recipes?search=risotto&page=1&pageSize=12`)'.<br>2. Thực thi workload (Dataset 5.000 recipes, 50 VUs tìm kiếm đa từ khóa (`chicken,pasta,soup`)) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Dataset 5.000 recipes, 50 VUs tìm kiếm đa từ khóa (`chicken,pasta,soup`) |
| 8 | **Kết quả mong đợi** | Thời gian phản hồi `p95 <= 1.000ms` (`PERF-05`); kết hợp debounce 300ms ở frontend giảm > 70% số request thừa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 43. NFR-PERF-0043 — Stress Ramp Test (`k6-stress-test.js`): Tăng bậc thang từ 100 -> 300 -> 600 VUs để xác định điểm bão hòa (Saturation Point) [NFR-PERF-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0043 |
| 3 | **Tên kiểm thử** | Stress Ramp Test (`k6-stress-test.js`): Tăng bậc thang từ 100 -> 300 -> 600 VUs để xác định điểm bão hòa (Saturation Point) [NFR-PERF-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Stress Ramp Test (`k6-stress-test.js`): Tăng bậc thang từ 100 -> 300 -> 600 VUs để xác định điểm bão hòa (Saturation Point). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Stress Ramp Test (`k6-stress-test.js`): Tăng bậc thang từ 100 -> 300 -> 600 VUs để xác định điểm bão hòa (Saturation Point)'.<br>2. Thực thi workload (Tăng tải liên tục tới 600 VUs) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Tăng tải liên tục tới 600 VUs |
| 8 | **Kết quả mong đợi** | Xác định rõ ngưỡng VU bắt đầu vượt 5% lỗi; sau khi hạ tải về 50 VUs, toàn bộ 8 microservice tự phục hồi hoàn toàn không treo connection pool. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 44. NFR-PERF-0044 — Spike Test (`k6-spike-test.js`): Đột biến 0 -> 300 VUs trong 10 giây ngay thời điểm Admin công bố Winner cuộc thi [NFR-PERF-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0044 |
| 3 | **Tên kiểm thử** | Spike Test (`k6-spike-test.js`): Đột biến 0 -> 300 VUs trong 10 giây ngay thời điểm Admin công bố Winner cuộc thi [NFR-PERF-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Spike Test (`k6-spike-test.js`): Đột biến 0 -> 300 VUs trong 10 giây ngay thời điểm Admin công bố Winner cuộc thi. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Spike Test (`k6-spike-test.js`): Đột biến 0 -> 300 VUs trong 10 giây ngay thời điểm Admin công bố Winner cuộc thi'.<br>2. Thực thi workload (Burst 300 VUs đọc `/api/announcements`, `/api/contests` & kết nối `/hub/notifications`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Burst 300 VUs đọc `/api/announcements`, `/api/contests` & kết nối `/hub/notifications` |
| 8 | **Kết quả mong đợi** | Không container nào OOM/restart; tỷ lệ lỗi `< 2%` trong đỉnh spike và về `0%` ngay sau spike. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 45. NFR-PERF-0045 — Soak / Endurance Test (50 VUs liên tục trong 4 giờ): Kiểm tra rò rỉ bộ nhớ (Memory Leak), kết nối SQL, kênh RabbitMQ và Socket SignalR [NFR-PERF-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0045 |
| 3 | **Tên kiểm thử** | Soak / Endurance Test (50 VUs liên tục trong 4 giờ): Kiểm tra rò rỉ bộ nhớ (Memory Leak), kết nối SQL, kênh RabbitMQ và Socket SignalR [NFR-PERF-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Soak / Endurance Test (50 VUs liên tục trong 4 giờ): Kiểm tra rò rỉ bộ nhớ (Memory Leak), kết nối SQL, kênh RabbitMQ và Socket SignalR. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Soak / Endurance Test (50 VUs liên tục trong 4 giờ): Kiểm tra rò rỉ bộ nhớ (Memory Leak), kết nối SQL, kênh RabbitMQ và Socket SignalR'.<br>2. Thực thi workload (50 VUs duy trì 4h) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | 50 VUs duy trì 4h |
| 8 | **Kết quả mong đợi** | Đồ thị RAM của cả 9 process .NET đi ngang ổn định (không tăng tuyến tính), không cạn kiệt `SqlConnection` hay file descriptors. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 46. NFR-PERF-0046 — PERF-09 Chốt chặn Phân trang Bắt buộc (`Math.Clamp(pageSize, 1, 50)`): Thử yêu cầu `pageSize=10000` hoặc `pageSize=-5` [NFR-PERF-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0046 |
| 3 | **Tên kiểm thử** | PERF-09 Chốt chặn Phân trang Bắt buộc (`Math.Clamp(pageSize, 1, 50)`): Thử yêu cầu `pageSize=10000` hoặc `pageSize=-5` [NFR-PERF-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-09 Chốt chặn Phân trang Bắt buộc (`Math.Clamp(pageSize, 1, 50)`): Thử yêu cầu `pageSize=10000` hoặc `pageSize=-5`. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-09 Chốt chặn Phân trang Bắt buộc (`Math.Clamp(pageSize, 1, 50)`): Thử yêu cầu `pageSize=10000` hoặc `pageSize=-5`'.<br>2. Thực thi workload (Gửi `pageSize=10000` tới `/api/recipes/paged`, `/tips/paged`, `/contests/paged`, `/announcements/paged`, `/feedbacks/paged`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Gửi `pageSize=10000` tới `/api/recipes/paged`, `/tips/paged`, `/contests/paged`, `/announcements/paged`, `/feedbacks/paged` |
| 8 | **Kết quả mong đợi** | Tất cả API kẹp chặt tối đa `<= 50` bản ghi/lần trả về (`PERF-09`), ngăn chặn tấn công làm tràn bộ nhớ bằng truy vấn danh sách khổng lồ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 47. NFR-PERF-0047 — PERF-12 Kiểm toán Truy vấn EF Core: Không có lỗi N+1 Query, bắt buộc dùng `.AsNoTracking()` và `.Select()` DTO projection cho danh sách [NFR-PERF-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0047 |
| 3 | **Tên kiểm thử** | PERF-12 Kiểm toán Truy vấn EF Core: Không có lỗi N+1 Query, bắt buộc dùng `.AsNoTracking()` và `.Select()` DTO projection cho danh sách [NFR-PERF-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-12 Kiểm toán Truy vấn EF Core: Không có lỗi N+1 Query, bắt buộc dùng `.AsNoTracking()` và `.Select()` DTO projection cho danh sách. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-12 Kiểm toán Truy vấn EF Core: Không có lỗi N+1 Query, bắt buộc dùng `.AsNoTracking()` và `.Select()` DTO projection cho danh sách'.<br>2. Thực thi workload (Bật EF Core SQL Command Logger khi tải trang 50 recipes, contests, announcements) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Bật EF Core SQL Command Logger khi tải trang 50 recipes, contests, announcements |
| 8 | **Kết quả mong đợi** | Mỗi endpoint phân trang chỉ sinh tối đa `2` câu SQL (`COUNT` + `SELECT ... OFFSET FETCH`), không lặp `SELECT` theo từng dòng con. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 48. NFR-PERF-0048 — PERF-07 Kiểm tra Ngân sách Bundle JS Khởi đầu bằng `tests/performance/check-initial-bundle.mjs` (Gate 300 KB vs Mục tiêu SRS 250 KB gzip) [NFR-PERF-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0048 |
| 3 | **Tên kiểm thử** | PERF-07 Kiểm tra Ngân sách Bundle JS Khởi đầu bằng `tests/performance/check-initial-bundle.mjs` (Gate 300 KB vs Mục tiêu SRS 250 KB gzip) [NFR-PERF-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-07 Kiểm tra Ngân sách Bundle JS Khởi đầu bằng `tests/performance/check-initial-bundle.mjs` (Gate 300 KB vs Mục tiêu SRS 250 KB gzip). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-07 Kiểm tra Ngân sách Bundle JS Khởi đầu bằng `tests/performance/check-initial-bundle.mjs` (Gate 300 KB vs Mục tiêu SRS 250 KB gzip)'.<br>2. Thực thi workload (Chạy `npm run build` trong `frontend/` rồi chạy `node tests/performance/check-initial-bundle.mjs`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Chạy `npm run build` trong `frontend/` rồi chạy `node tests/performance/check-initial-bundle.mjs` |
| 8 | **Kết quả mong đợi** | Tổng dung lượng gzip của các module initial/modulepreload đạt gate `<= 300 KB` (và đối chiếu mục tiêu SRS `<= 250 KB`); `lazyChunkCount >= 1` xác nhận `React.lazy` tách chunk theo từng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 49. NFR-PERF-0049 — PERF-07 Tải lười theo Route (`React.lazy` trong `App.jsx`): Mở `/` hoặc `/login` không tải trước mã nguồn nặng của `AdminDashboardPage` [NFR-PERF-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0049 |
| 3 | **Tên kiểm thử** | PERF-07 Tải lười theo Route (`React.lazy` trong `App.jsx`): Mở `/` hoặc `/login` không tải trước mã nguồn nặng của `AdminDashboardPage` [NFR-PERF-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-07 Tải lười theo Route (`React.lazy` trong `App.jsx`): Mở `/` hoặc `/login` không tải trước mã nguồn nặng của `AdminDashboardPage`. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-07 Tải lười theo Route (`React.lazy` trong `App.jsx`): Mở `/` hoặc `/login` không tải trước mã nguồn nặng của `AdminDashboardPage`'.<br>2. Thực thi workload (Mở `/login` trong DevTools Network -> lọc tệp `.js`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Mở `/login` trong DevTools Network -> lọc tệp `.js` |
| 8 | **Kết quả mong đợi** | Chunk của `AdminDashboardPage`, `ContestDetailPage`, `ProfilePage` chỉ được tải khi người dùng điều hướng thực sự vào route tương ứng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 50. NFR-PERF-0050 — PERF-06 Core Web Vitals — Largest Contentful Paint (LCP <= 2.5s) trên Trang chủ `/`, `/recipes` và `/recipes/501` dưới mạng Fast 4G [NFR-PERF-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0050 |
| 3 | **Tên kiểm thử** | PERF-06 Core Web Vitals — Largest Contentful Paint (LCP <= 2.5s) trên Trang chủ `/`, `/recipes` và `/recipes/501` dưới mạng Fast 4G [NFR-PERF-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-06 Core Web Vitals — Largest Contentful Paint (LCP <= 2.5s) trên Trang chủ `/`, `/recipes` và `/recipes/501` dưới mạng Fast 4G. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-06 Core Web Vitals — Largest Contentful Paint (LCP <= 2.5s) trên Trang chủ `/`, `/recipes` và `/recipes/501` dưới mạng Fast 4G'.<br>2. Thực thi workload (Chạy Lighthouse CI ở giả lập 4G) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Chạy Lighthouse CI ở giả lập 4G |
| 8 | **Kết quả mong đợi** | Chỉ số LCP đạt `<= 2.5s`, First Contentful Paint (FCP) `< 1.8s`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 51. NFR-PERF-0051 — Core Web Vitals — Cumulative Layout Shift (`CLS < 0.1`): Skeleton loaders (`CulinarySkeleton`, `RecipeDetailSkeleton`) giữ khung ổn định [NFR-PERF-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0051 |
| 3 | **Tên kiểm thử** | Core Web Vitals — Cumulative Layout Shift (`CLS < 0.1`): Skeleton loaders (`CulinarySkeleton`, `RecipeDetailSkeleton`) giữ khung ổn định [NFR-PERF-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Core Web Vitals — Cumulative Layout Shift (`CLS < 0.1`): Skeleton loaders (`CulinarySkeleton`, `RecipeDetailSkeleton`) giữ khung ổn định. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Core Web Vitals — Cumulative Layout Shift (`CLS < 0.1`): Skeleton loaders (`CulinarySkeleton`, `RecipeDetailSkeleton`) giữ khung ổn định'.<br>2. Thực thi workload (Đo CLS khi tải `/recipes`, `/recipes/501`, `/faqs` với mạng trễ 600ms) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Đo CLS khi tải `/recipes`, `/recipes/501`, `/faqs` với mạng trễ 600ms |
| 8 | **Kết quả mong đợi** | Skeleton giữ đúng kích thước vùng chứa; `CLS < 0.1`, không bị giật nhảy nút bấm khi ảnh và dữ liệu đổ về. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 52. NFR-PERF-0052 — Core Web Vitals — Interaction to Next Paint (`INP <= 200ms`): Gõ tìm kiếm, chuyển tab lọc và mở modal trên danh sách dài [NFR-PERF-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0052 |
| 3 | **Tên kiểm thử** | Core Web Vitals — Interaction to Next Paint (`INP <= 200ms`): Gõ tìm kiếm, chuyển tab lọc và mở modal trên danh sách dài [NFR-PERF-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Core Web Vitals — Interaction to Next Paint (`INP <= 200ms`): Gõ tìm kiếm, chuyển tab lọc và mở modal trên danh sách dài. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Core Web Vitals — Interaction to Next Paint (`INP <= 200ms`): Gõ tìm kiếm, chuyển tab lọc và mở modal trên danh sách dài'.<br>2. Thực thi workload (Đo INP trên `/recipes` và `/admin`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Đo INP trên `/recipes` và `/admin` |
| 8 | **Kết quả mong đợi** | Phản hồi giao diện mượt `INP <= 200ms`; không khóa main thread. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 53. NFR-PERF-0053 — PERF-08 Tối ưu Hóa Hình ảnh: Định dạng hiện đại (WebP), kích thước hợp lý và lazy-loading cho lưới thẻ bên dưới màn hình đầu [NFR-PERF-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0053 |
| 3 | **Tên kiểm thử** | PERF-08 Tối ưu Hóa Hình ảnh: Định dạng hiện đại (WebP), kích thước hợp lý và lazy-loading cho lưới thẻ bên dưới màn hình đầu [NFR-PERF-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: PERF-08 Tối ưu Hóa Hình ảnh: Định dạng hiện đại (WebP), kích thước hợp lý và lazy-loading cho lưới thẻ bên dưới màn hình đầu. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'PERF-08 Tối ưu Hóa Hình ảnh: Định dạng hiện đại (WebP), kích thước hợp lý và lazy-loading cho lưới thẻ bên dưới màn hình đầu'.<br>2. Thực thi workload (Kiểm tra các thẻ `<img>` trong `RecipeCard` và danh mục `/recipes`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Kiểm tra các thẻ `<img>` trong `RecipeCard` và danh mục `/recipes` |
| 8 | **Kết quả mong đợi** | Ảnh ngoài khung nhìn đầu không chặn LCP; ảnh lỗi tự chuyển sang fallback nhẹ không lặp request lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 54. NFR-PERF-0054 — Hiệu năng Nén Phản hồi HTTP (`Gzip` / `Brotli`) cho payload JSON danh sách và tài nguyên tĩnh qua Nginx & Gateway [NFR-PERF-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0054 |
| 3 | **Tên kiểm thử** | Hiệu năng Nén Phản hồi HTTP (`Gzip` / `Brotli`) cho payload JSON danh sách và tài nguyên tĩnh qua Nginx & Gateway [NFR-PERF-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Hiệu năng Nén Phản hồi HTTP (`Gzip` / `Brotli`) cho payload JSON danh sách và tài nguyên tĩnh qua Nginx & Gateway. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Hiệu năng Nén Phản hồi HTTP (`Gzip` / `Brotli`) cho payload JSON danh sách và tài nguyên tĩnh qua Nginx & Gateway'.<br>2. Thực thi workload (Gửi `Accept-Encoding: br, gzip` tới `:3000` và `:8000/api/recipes`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Gửi `Accept-Encoding: br, gzip` tới `:3000` và `:8000/api/recipes` |
| 8 | **Kết quả mong đợi** | Phản hồi lớn được nén `br` hoặc `gzip`, giảm > 65% băng thông truyền tải. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 55. NFR-PERF-0055 — Hiệu năng Enrichment Song song `withCommunityShareCounts` trên `api.js`: Timeout cứng `5000ms` không kéo chậm toàn trang khi Community trễ [NFR-PERF-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0055 |
| 3 | **Tên kiểm thử** | Hiệu năng Enrichment Song song `withCommunityShareCounts` trên `api.js`: Timeout cứng `5000ms` không kéo chậm toàn trang khi Community trễ [NFR-PERF-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Hiệu năng Enrichment Song song `withCommunityShareCounts` trên `api.js`: Timeout cứng `5000ms` không kéo chậm toàn trang khi Community trễ. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Hiệu năng Enrichment Song song `withCommunityShareCounts` trên `api.js`: Timeout cứng `5000ms` không kéo chậm toàn trang khi Community trễ'.<br>2. Thực thi workload (Giả lập `/api/recipes/share-counts` trễ 6s trong khi `/api/recipes` trả trong 80ms) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Giả lập `/api/recipes/share-counts` trễ 6s trong khi `/api/recipes` trả trong 80ms |
| 8 | **Kết quả mong đợi** | Timeout 5s cắt gọn nhánh phụ và vẫn render công thức, không treo vĩnh viễn tab trình duyệt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 56. NFR-PERF-0056 — Hiệu năng Worker Outbox RabbitMQ (`RabbitMqOutboxPublisherBase`): Quét theo lô có giới hạn (batching) không khóa bảng giao dịch chính [NFR-PERF-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0056 |
| 3 | **Tên kiểm thử** | Hiệu năng Worker Outbox RabbitMQ (`RabbitMqOutboxPublisherBase`): Quét theo lô có giới hạn (batching) không khóa bảng giao dịch chính [NFR-PERF-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Hiệu năng Worker Outbox RabbitMQ (`RabbitMqOutboxPublisherBase`): Quét theo lô có giới hạn (batching) không khóa bảng giao dịch chính. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Hiệu năng Worker Outbox RabbitMQ (`RabbitMqOutboxPublisherBase`): Quét theo lô có giới hạn (batching) không khóa bảng giao dịch chính'.<br>2. Thực thi workload (Đổ 1.000 bản ghi vào `OutboxMessages`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Đổ 1.000 bản ghi vào `OutboxMessages` |
| 8 | **Kết quả mong đợi** | Worker đẩy hết 1.000 sự kiện sang RabbitMQ tuần tự theo lô mượt mà, độ trễ API ghi chính vẫn `< 800ms`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 57. NFR-PERF-0057 — Hiệu năng Fanout Thông báo (`ProcessContestCreatedAsync` / `ProcessRecipePublishedAsync`) tới 5.000 thuê bao Active [NFR-PERF-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0057 |
| 3 | **Tên kiểm thử** | Hiệu năng Fanout Thông báo (`ProcessContestCreatedAsync` / `ProcessRecipePublishedAsync`) tới 5.000 thuê bao Active [NFR-PERF-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Hiệu năng Fanout Thông báo (`ProcessContestCreatedAsync` / `ProcessRecipePublishedAsync`) tới 5.000 thuê bao Active. |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Hiệu năng Fanout Thông báo (`ProcessContestCreatedAsync` / `ProcessRecipePublishedAsync`) tới 5.000 thuê bao Active'.<br>2. Thực thi workload (Seed 5.000 `NotificationRecipients` Active -> phát 1 sự kiện `recipe.published`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Seed 5.000 `NotificationRecipients` Active -> phát 1 sự kiện `recipe.published` |
| 8 | **Kết quả mong đợi** | Xử lý bất đồng bộ trên `notification-service` không chặn API xuất bản của Chef/Admin trên `catalog-service` (API xuất bản trả ngay `< 300ms`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 58. NFR-PERF-0058 — Hiệu năng Kết nối Đồng thời SignalR (`/hub/notifications` & `/hub/contests` với 200 WebSocket clients) [NFR-PERF-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0058 |
| 3 | **Tên kiểm thử** | Hiệu năng Kết nối Đồng thời SignalR (`/hub/notifications` & `/hub/contests` với 200 WebSocket clients) [NFR-PERF-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Hiệu năng Kết nối Đồng thời SignalR (`/hub/notifications` & `/hub/contests` với 200 WebSocket clients). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Hiệu năng Kết nối Đồng thời SignalR (`/hub/notifications` & `/hub/contests` với 200 WebSocket clients)'.<br>2. Thực thi workload (200 kết nối SignalR mở đồng thời nhận sự kiện `contestVoteUpdated`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | 200 kết nối SignalR mở đồng thời nhận sự kiện `contestVoteUpdated` |
| 8 | **Kết quả mong đợi** | Bản tin realtime tới 200 client trong `< 500ms`, không rớt kết nối hàng loạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 59. NFR-PERF-0059 — Hiệu năng Khởi động & Healthcheck toàn Stack Compose (`start_period <= 45s`) [NFR-PERF-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0059 |
| 3 | **Tên kiểm thử** | Hiệu năng Khởi động & Healthcheck toàn Stack Compose (`start_period <= 45s`) [NFR-PERF-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Hiệu năng Khởi động & Healthcheck toàn Stack Compose (`start_period <= 45s`). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Hiệu năng Khởi động & Healthcheck toàn Stack Compose (`start_period <= 45s`)'.<br>2. Thực thi workload (Đo thời gian từ `docker compose up -d` đến khi tất cả 12 container `healthy`) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Đo thời gian từ `docker compose up -d` đến khi tất cả 12 container `healthy` |
| 8 | **Kết quả mong đợi** | Toàn bộ microservice hoàn tất EF migration/import và đạt `healthy` trong khung thời gian cấu hình. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |

### 60. NFR-PERF-0060 — Hiệu năng Xuất & Đọc Sổ Kiểm thử Lớn (12.460 dòng CSV/XLSX QA Tooling) [NFR-PERF-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | NFR-PERF-0060 |
| 3 | **Tên kiểm thử** | Hiệu năng Xuất & Đọc Sổ Kiểm thử Lớn (12.460 dòng CSV/XLSX QA Tooling) [NFR-PERF-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hiệu năng chuyên sâu theo SRS-04 & bộ công cụ k6/Vite của dự án: Hiệu năng Xuất & Đọc Sổ Kiểm thử Lớn (12.460 dòng CSV/XLSX QA Tooling). |
| 5 | **Môi trường kiểm thử** | Môi trường Performance QA cô lập có giới hạn CPU/RAM xác định; k6 runner (`k6-load-test.js`, `k6-stress-test.js`, `k6-spike-test.js`, `k6-workbook-performance.js`) + Lighthouse CI + `node tests/performance/check-initial-bundle.mjs`; dữ liệu tổng hợp chuẩn SRS-04 (5.000 users, 5.000 recipes, 2.000 tips, 50.000 feedbacks); đo riêng Redis Cold vs Warm. |
| 6 | **Các bước thực hiện** | 1. Chuẩn bị môi trường QA cô lập và dữ liệu seed đúng quy mô cho bài đo 'Hiệu năng Xuất & Đọc Sổ Kiểm thử Lớn (12.460 dòng CSV/XLSX QA Tooling)'.<br>2. Thực thi workload (Chạy pipeline sinh dữ liệu kiểm thử dự án) bằng công cụ chuẩn (k6 / Lighthouse / check-initial-bundle / EF Logger).<br>3. Thu thập chỉ số thực tế và đối chiếu ngưỡng SLO trong SRS-04. |
| 7 | **Dữ liệu để kiểm thử** | Chạy pipeline sinh dữ liệu kiểm thử dự án |
| 8 | **Kết quả mong đợi** | Hoàn tất tạo CSV + 13 Workbook XLSX có công thức trong `< 30s` không tràn bộ nhớ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/04-srs-performance.md (PERF-01..12); tests/load-tests/k6-*.js; tests/performance/check-initial-bundle.mjs. |
