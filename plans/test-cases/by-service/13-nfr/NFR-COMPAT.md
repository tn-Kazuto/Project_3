# NFR-COMPAT — Tương thích đa trình duyệt, đa thiết bị (`NFR-CMP-01`), Khung nhìn `360/768/1280px`, Zoom `200%` & Bản địa hóa UTC/USD

- **Service / Miền kiểm thử:** `13-nfr` — Kiểm thử Phi Chức Năng Toàn Hệ Thống (Security · Performance · Resilience · Accessibility · Compatibility)
- **Thành phần & Công cụ liên quan:** Chromium (Chrome/Edge), Mozilla Firefox, Apple WebKit (Safari macOS), Chrome Android, Safari iOS, CSS Custom Properties (`luxury-tokens.css`), `@media print`
- **Đặc tả SRS & Mã nguồn đối chiếu:** `srsdetails/files/02-srs-non-functional.md`, `srsdetails/files/05-srs-ui-ux.md`, `frontend/src/styles/luxury-tokens.css`
- **Fixture & Cấu hình chuẩn:** 5 engine trình duyệt x 3 kích thước màn hình chuẩn (`360x800`, `768x1024`, `1280x800`) x 2 chế độ tỷ lệ (`100%` chuẩn + `200%` zoom/print/UTC-to-local).
- **Tổng số test case:** **30** (`Critical`: 0 · `Major`: 15 · `Minor`: 15)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường chuẩn hóa.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NFR-COMPAT-0001` | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0001] | Major | Untested |
| 2 | `NFR-COMPAT-0002` | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0002] | Minor | Untested |
| 3 | `NFR-COMPAT-0003` | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0003] | Major | Untested |
| 4 | `NFR-COMPAT-0004` | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0004] | Minor | Untested |
| 5 | `NFR-COMPAT-0005` | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0005] | Major | Untested |
| 6 | `NFR-COMPAT-0006` | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0006] | Minor | Untested |
| 7 | `NFR-COMPAT-0007` | Tương thích [Desktop Mozilla Firefox] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0007] | Major | Untested |
| 8 | `NFR-COMPAT-0008` | Tương thích [Desktop Mozilla Firefox] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0008] | Minor | Untested |
| 9 | `NFR-COMPAT-0009` | Tương thích [Desktop Mozilla Firefox] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0009] | Major | Untested |
| 10 | `NFR-COMPAT-0010` | Tương thích [Desktop Mozilla Firefox] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0010] | Minor | Untested |
| 11 | `NFR-COMPAT-0011` | Tương thích [Desktop Mozilla Firefox] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0011] | Major | Untested |
| 12 | `NFR-COMPAT-0012` | Tương thích [Desktop Mozilla Firefox] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0012] | Minor | Untested |
| 13 | `NFR-COMPAT-0013` | Tương thích [Desktop Apple WebKit (Safari macOS)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0013] | Major | Untested |
| 14 | `NFR-COMPAT-0014` | Tương thích [Desktop Apple WebKit (Safari macOS)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0014] | Minor | Untested |
| 15 | `NFR-COMPAT-0015` | Tương thích [Desktop Apple WebKit (Safari macOS)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0015] | Major | Untested |
| 16 | `NFR-COMPAT-0016` | Tương thích [Desktop Apple WebKit (Safari macOS)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0016] | Minor | Untested |
| 17 | `NFR-COMPAT-0017` | Tương thích [Desktop Apple WebKit (Safari macOS)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0017] | Major | Untested |
| 18 | `NFR-COMPAT-0018` | Tương thích [Desktop Apple WebKit (Safari macOS)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0018] | Minor | Untested |
| 19 | `NFR-COMPAT-0019` | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0019] | Major | Untested |
| 20 | `NFR-COMPAT-0020` | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0020] | Minor | Untested |
| 21 | `NFR-COMPAT-0021` | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0021] | Major | Untested |
| 22 | `NFR-COMPAT-0022` | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0022] | Minor | Untested |
| 23 | `NFR-COMPAT-0023` | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0023] | Major | Untested |
| 24 | `NFR-COMPAT-0024` | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0024] | Minor | Untested |
| 25 | `NFR-COMPAT-0025` | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0025] | Major | Untested |
| 26 | `NFR-COMPAT-0026` | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0026] | Minor | Untested |
| 27 | `NFR-COMPAT-0027` | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0027] | Major | Untested |
| 28 | `NFR-COMPAT-0028` | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0028] | Minor | Untested |
| 29 | `NFR-COMPAT-0029` | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0029] | Major | Untested |
| 30 | `NFR-COMPAT-0030` | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0030] | Minor | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NFR-COMPAT-0001 — Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0001 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Chromium (Chrome / Microsoft Edge) (Blink engine — latest 2 versions) ở khung nhìn Mobile 360x800 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Chromium (Chrome / Microsoft Edge)' với viewport `360x800`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Chromium (Chrome / Microsoft Edge)' (Blink engine — latest 2 versions); viewport='360x800'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Desktop Chromium (Chrome / Microsoft Edge) ở Mobile 360x800 px: Menu thu gọn hamburger `< 768px` (`UI-01`), lưới thẻ 1 cột, bảng Admin cuộn ngang trong vùng bọc, modal vừa khít không tràn màn hình. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 2. NFR-COMPAT-0002 — Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0002 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Chromium (Chrome / Microsoft Edge) (Blink engine — latest 2 versions) ở khung nhìn Mobile 360x800 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Chromium (Chrome / Microsoft Edge)' với viewport `360x800`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Chromium (Chrome / Microsoft Edge)' (Blink engine — latest 2 versions); viewport='360x800'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Desktop Chromium (Chrome / Microsoft Edge) ở Mobile 360x800 px: Menu thu gọn hamburger `< 768px` (`UI-01`), lưới thẻ 1 cột, bảng Admin cuộn ngang trong vùng bọc, modal vừa khít không tràn màn hình. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 3. NFR-COMPAT-0003 — Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0003 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Chromium (Chrome / Microsoft Edge) (Blink engine — latest 2 versions) ở khung nhìn Tablet 768x1024 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Chromium (Chrome / Microsoft Edge)' với viewport `768x1024`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Chromium (Chrome / Microsoft Edge)' (Blink engine — latest 2 versions); viewport='768x1024'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Desktop Chromium (Chrome / Microsoft Edge) ở Tablet 768x1024 px: Bố cục 2 cột thích ứng mượt cho `/recipes`, `/register` (so sánh 2 gói), `/contests`; không chồng lấp thanh điều hướng. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 4. NFR-COMPAT-0004 — Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0004 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Chromium (Chrome / Microsoft Edge) (Blink engine — latest 2 versions) ở khung nhìn Tablet 768x1024 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Chromium (Chrome / Microsoft Edge)' với viewport `768x1024`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Chromium (Chrome / Microsoft Edge)' (Blink engine — latest 2 versions); viewport='768x1024'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Desktop Chromium (Chrome / Microsoft Edge) ở Tablet 768x1024 px: Bố cục 2 cột thích ứng mượt cho `/recipes`, `/register` (so sánh 2 gói), `/contests`; không chồng lấp thanh điều hướng. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 5. NFR-COMPAT-0005 — Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0005 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Chromium (Chrome / Microsoft Edge) (Blink engine — latest 2 versions) ở khung nhìn Desktop 1280x800 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Chromium (Chrome / Microsoft Edge)' với viewport `1280x800`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Chromium (Chrome / Microsoft Edge)' (Blink engine — latest 2 versions); viewport='1280x800'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Desktop Chromium (Chrome / Microsoft Edge) ở Desktop 1280x800 px: Hiển thị đầy đủ hero 2 cột `/login`, lưới 3–4 cột `/recipes`, bảng quản trị rộng, typography serif/monospace sắc nét theo `luxury-tokens.css`. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 6. NFR-COMPAT-0006 — Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0006 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Chromium (Chrome / Microsoft Edge)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Chromium (Chrome / Microsoft Edge) (Blink engine — latest 2 versions) ở khung nhìn Desktop 1280x800 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Chromium (Chrome / Microsoft Edge)' với viewport `1280x800`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Chromium (Chrome / Microsoft Edge)' (Blink engine — latest 2 versions); viewport='1280x800'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Desktop Chromium (Chrome / Microsoft Edge) ở Desktop 1280x800 px: Hiển thị đầy đủ hero 2 cột `/login`, lưới 3–4 cột `/recipes`, bảng quản trị rộng, typography serif/monospace sắc nét theo `luxury-tokens.css`. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 7. NFR-COMPAT-0007 — Tương thích [Desktop Mozilla Firefox] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0007 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Mozilla Firefox] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Mozilla Firefox (Gecko engine — latest 2 versions) ở khung nhìn Mobile 360x800 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Mozilla Firefox' với viewport `360x800`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Mozilla Firefox' (Gecko engine — latest 2 versions); viewport='360x800'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Desktop Mozilla Firefox ở Mobile 360x800 px: Menu thu gọn hamburger `< 768px` (`UI-01`), lưới thẻ 1 cột, bảng Admin cuộn ngang trong vùng bọc, modal vừa khít không tràn màn hình. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 8. NFR-COMPAT-0008 — Tương thích [Desktop Mozilla Firefox] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0008 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Mozilla Firefox] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Mozilla Firefox (Gecko engine — latest 2 versions) ở khung nhìn Mobile 360x800 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Mozilla Firefox' với viewport `360x800`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Mozilla Firefox' (Gecko engine — latest 2 versions); viewport='360x800'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Desktop Mozilla Firefox ở Mobile 360x800 px: Menu thu gọn hamburger `< 768px` (`UI-01`), lưới thẻ 1 cột, bảng Admin cuộn ngang trong vùng bọc, modal vừa khít không tràn màn hình. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 9. NFR-COMPAT-0009 — Tương thích [Desktop Mozilla Firefox] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0009 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Mozilla Firefox] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Mozilla Firefox (Gecko engine — latest 2 versions) ở khung nhìn Tablet 768x1024 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Mozilla Firefox' với viewport `768x1024`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Mozilla Firefox' (Gecko engine — latest 2 versions); viewport='768x1024'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Desktop Mozilla Firefox ở Tablet 768x1024 px: Bố cục 2 cột thích ứng mượt cho `/recipes`, `/register` (so sánh 2 gói), `/contests`; không chồng lấp thanh điều hướng. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 10. NFR-COMPAT-0010 — Tương thích [Desktop Mozilla Firefox] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0010 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Mozilla Firefox] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Mozilla Firefox (Gecko engine — latest 2 versions) ở khung nhìn Tablet 768x1024 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Mozilla Firefox' với viewport `768x1024`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Mozilla Firefox' (Gecko engine — latest 2 versions); viewport='768x1024'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Desktop Mozilla Firefox ở Tablet 768x1024 px: Bố cục 2 cột thích ứng mượt cho `/recipes`, `/register` (so sánh 2 gói), `/contests`; không chồng lấp thanh điều hướng. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 11. NFR-COMPAT-0011 — Tương thích [Desktop Mozilla Firefox] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0011 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Mozilla Firefox] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Mozilla Firefox (Gecko engine — latest 2 versions) ở khung nhìn Desktop 1280x800 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Mozilla Firefox' với viewport `1280x800`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Mozilla Firefox' (Gecko engine — latest 2 versions); viewport='1280x800'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Desktop Mozilla Firefox ở Desktop 1280x800 px: Hiển thị đầy đủ hero 2 cột `/login`, lưới 3–4 cột `/recipes`, bảng quản trị rộng, typography serif/monospace sắc nét theo `luxury-tokens.css`. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 12. NFR-COMPAT-0012 — Tương thích [Desktop Mozilla Firefox] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0012 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Mozilla Firefox] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Mozilla Firefox (Gecko engine — latest 2 versions) ở khung nhìn Desktop 1280x800 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Mozilla Firefox' với viewport `1280x800`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Mozilla Firefox' (Gecko engine — latest 2 versions); viewport='1280x800'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Desktop Mozilla Firefox ở Desktop 1280x800 px: Hiển thị đầy đủ hero 2 cột `/login`, lưới 3–4 cột `/recipes`, bảng quản trị rộng, typography serif/monospace sắc nét theo `luxury-tokens.css`. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 13. NFR-COMPAT-0013 — Tương thích [Desktop Apple WebKit (Safari macOS)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0013 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Apple WebKit (Safari macOS)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Apple WebKit (Safari macOS) (WebKit engine — latest 2 versions) ở khung nhìn Mobile 360x800 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Apple WebKit (Safari macOS)' với viewport `360x800`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Apple WebKit (Safari macOS)' (WebKit engine — latest 2 versions); viewport='360x800'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Desktop Apple WebKit (Safari macOS) ở Mobile 360x800 px: Menu thu gọn hamburger `< 768px` (`UI-01`), lưới thẻ 1 cột, bảng Admin cuộn ngang trong vùng bọc, modal vừa khít không tràn màn hình. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 14. NFR-COMPAT-0014 — Tương thích [Desktop Apple WebKit (Safari macOS)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0014 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Apple WebKit (Safari macOS)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Apple WebKit (Safari macOS) (WebKit engine — latest 2 versions) ở khung nhìn Mobile 360x800 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Apple WebKit (Safari macOS)' với viewport `360x800`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Apple WebKit (Safari macOS)' (WebKit engine — latest 2 versions); viewport='360x800'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Desktop Apple WebKit (Safari macOS) ở Mobile 360x800 px: Menu thu gọn hamburger `< 768px` (`UI-01`), lưới thẻ 1 cột, bảng Admin cuộn ngang trong vùng bọc, modal vừa khít không tràn màn hình. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 15. NFR-COMPAT-0015 — Tương thích [Desktop Apple WebKit (Safari macOS)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0015 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Apple WebKit (Safari macOS)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Apple WebKit (Safari macOS) (WebKit engine — latest 2 versions) ở khung nhìn Tablet 768x1024 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Apple WebKit (Safari macOS)' với viewport `768x1024`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Apple WebKit (Safari macOS)' (WebKit engine — latest 2 versions); viewport='768x1024'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Desktop Apple WebKit (Safari macOS) ở Tablet 768x1024 px: Bố cục 2 cột thích ứng mượt cho `/recipes`, `/register` (so sánh 2 gói), `/contests`; không chồng lấp thanh điều hướng. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 16. NFR-COMPAT-0016 — Tương thích [Desktop Apple WebKit (Safari macOS)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0016 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Apple WebKit (Safari macOS)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Apple WebKit (Safari macOS) (WebKit engine — latest 2 versions) ở khung nhìn Tablet 768x1024 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Apple WebKit (Safari macOS)' với viewport `768x1024`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Apple WebKit (Safari macOS)' (WebKit engine — latest 2 versions); viewport='768x1024'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Desktop Apple WebKit (Safari macOS) ở Tablet 768x1024 px: Bố cục 2 cột thích ứng mượt cho `/recipes`, `/register` (so sánh 2 gói), `/contests`; không chồng lấp thanh điều hướng. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 17. NFR-COMPAT-0017 — Tương thích [Desktop Apple WebKit (Safari macOS)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0017 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Apple WebKit (Safari macOS)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Apple WebKit (Safari macOS) (WebKit engine — latest 2 versions) ở khung nhìn Desktop 1280x800 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Apple WebKit (Safari macOS)' với viewport `1280x800`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Apple WebKit (Safari macOS)' (WebKit engine — latest 2 versions); viewport='1280x800'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Desktop Apple WebKit (Safari macOS) ở Desktop 1280x800 px: Hiển thị đầy đủ hero 2 cột `/login`, lưới 3–4 cột `/recipes`, bảng quản trị rộng, typography serif/monospace sắc nét theo `luxury-tokens.css`. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 18. NFR-COMPAT-0018 — Tương thích [Desktop Apple WebKit (Safari macOS)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0018 |
| 3 | **Tên kiểm thử** | Tương thích [Desktop Apple WebKit (Safari macOS)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Desktop Apple WebKit (Safari macOS) (WebKit engine — latest 2 versions) ở khung nhìn Desktop 1280x800 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Desktop Apple WebKit (Safari macOS)' với viewport `1280x800`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Desktop Apple WebKit (Safari macOS)' (WebKit engine — latest 2 versions); viewport='1280x800'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Desktop Apple WebKit (Safari macOS) ở Desktop 1280x800 px: Hiển thị đầy đủ hero 2 cột `/login`, lưới 3–4 cột `/recipes`, bảng quản trị rộng, typography serif/monospace sắc nét theo `luxury-tokens.css`. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 19. NFR-COMPAT-0019 — Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0019 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Chrome trên Android (Pixel 7 Emulation) (Android mobile touch + dvh/sticky viewport) ở khung nhìn Mobile 360x800 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Chrome trên Android (Pixel 7 Emulation)' với viewport `360x800`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Chrome trên Android (Pixel 7 Emulation)' (Android mobile touch + dvh/sticky viewport); viewport='360x800'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Mobile Chrome trên Android (Pixel 7 Emulation) ở Mobile 360x800 px: Menu thu gọn hamburger `< 768px` (`UI-01`), lưới thẻ 1 cột, bảng Admin cuộn ngang trong vùng bọc, modal vừa khít không tràn màn hình. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 20. NFR-COMPAT-0020 — Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0020 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Chrome trên Android (Pixel 7 Emulation) (Android mobile touch + dvh/sticky viewport) ở khung nhìn Mobile 360x800 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Chrome trên Android (Pixel 7 Emulation)' với viewport `360x800`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Chrome trên Android (Pixel 7 Emulation)' (Android mobile touch + dvh/sticky viewport); viewport='360x800'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Mobile Chrome trên Android (Pixel 7 Emulation) ở Mobile 360x800 px: Menu thu gọn hamburger `< 768px` (`UI-01`), lưới thẻ 1 cột, bảng Admin cuộn ngang trong vùng bọc, modal vừa khít không tràn màn hình. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 21. NFR-COMPAT-0021 — Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0021 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Chrome trên Android (Pixel 7 Emulation) (Android mobile touch + dvh/sticky viewport) ở khung nhìn Tablet 768x1024 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Chrome trên Android (Pixel 7 Emulation)' với viewport `768x1024`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Chrome trên Android (Pixel 7 Emulation)' (Android mobile touch + dvh/sticky viewport); viewport='768x1024'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Mobile Chrome trên Android (Pixel 7 Emulation) ở Tablet 768x1024 px: Bố cục 2 cột thích ứng mượt cho `/recipes`, `/register` (so sánh 2 gói), `/contests`; không chồng lấp thanh điều hướng. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 22. NFR-COMPAT-0022 — Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0022 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Chrome trên Android (Pixel 7 Emulation) (Android mobile touch + dvh/sticky viewport) ở khung nhìn Tablet 768x1024 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Chrome trên Android (Pixel 7 Emulation)' với viewport `768x1024`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Chrome trên Android (Pixel 7 Emulation)' (Android mobile touch + dvh/sticky viewport); viewport='768x1024'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Mobile Chrome trên Android (Pixel 7 Emulation) ở Tablet 768x1024 px: Bố cục 2 cột thích ứng mượt cho `/recipes`, `/register` (so sánh 2 gói), `/contests`; không chồng lấp thanh điều hướng. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 23. NFR-COMPAT-0023 — Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0023 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Chrome trên Android (Pixel 7 Emulation) (Android mobile touch + dvh/sticky viewport) ở khung nhìn Desktop 1280x800 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Chrome trên Android (Pixel 7 Emulation)' với viewport `1280x800`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Chrome trên Android (Pixel 7 Emulation)' (Android mobile touch + dvh/sticky viewport); viewport='1280x800'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Mobile Chrome trên Android (Pixel 7 Emulation) ở Desktop 1280x800 px: Hiển thị đầy đủ hero 2 cột `/login`, lưới 3–4 cột `/recipes`, bảng quản trị rộng, typography serif/monospace sắc nét theo `luxury-tokens.css`. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 24. NFR-COMPAT-0024 — Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0024 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Chrome trên Android (Pixel 7 Emulation)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Chrome trên Android (Pixel 7 Emulation) (Android mobile touch + dvh/sticky viewport) ở khung nhìn Desktop 1280x800 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Chrome trên Android (Pixel 7 Emulation)' với viewport `1280x800`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Chrome trên Android (Pixel 7 Emulation)' (Android mobile touch + dvh/sticky viewport); viewport='1280x800'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Mobile Chrome trên Android (Pixel 7 Emulation) ở Desktop 1280x800 px: Hiển thị đầy đủ hero 2 cột `/login`, lưới 3–4 cột `/recipes`, bảng quản trị rộng, typography serif/monospace sắc nét theo `luxury-tokens.css`. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 25. NFR-COMPAT-0025 — Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0025 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Mobile 360x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Safari trên iOS (iPhone 14 Emulation) (iOS WebKit touch + safe-area + date/cookie behavior) ở khung nhìn Mobile 360x800 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Safari trên iOS (iPhone 14 Emulation)' với viewport `360x800`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Safari trên iOS (iPhone 14 Emulation)' (iOS WebKit touch + safe-area + date/cookie behavior); viewport='360x800'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Mobile Safari trên iOS (iPhone 14 Emulation) ở Mobile 360x800 px: Menu thu gọn hamburger `< 768px` (`UI-01`), lưới thẻ 1 cột, bảng Admin cuộn ngang trong vùng bọc, modal vừa khít không tràn màn hình. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 26. NFR-COMPAT-0026 — Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0026 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Mobile 360x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Safari trên iOS (iPhone 14 Emulation) (iOS WebKit touch + safe-area + date/cookie behavior) ở khung nhìn Mobile 360x800 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Safari trên iOS (iPhone 14 Emulation)' với viewport `360x800`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Safari trên iOS (iPhone 14 Emulation)' (iOS WebKit touch + safe-area + date/cookie behavior); viewport='360x800'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Mobile Safari trên iOS (iPhone 14 Emulation) ở Mobile 360x800 px: Menu thu gọn hamburger `< 768px` (`UI-01`), lưới thẻ 1 cột, bảng Admin cuộn ngang trong vùng bọc, modal vừa khít không tràn màn hình. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 27. NFR-COMPAT-0027 — Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0027 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Tablet 768x1024 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Safari trên iOS (iPhone 14 Emulation) (iOS WebKit touch + safe-area + date/cookie behavior) ở khung nhìn Tablet 768x1024 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Safari trên iOS (iPhone 14 Emulation)' với viewport `768x1024`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Safari trên iOS (iPhone 14 Emulation)' (iOS WebKit touch + safe-area + date/cookie behavior); viewport='768x1024'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Mobile Safari trên iOS (iPhone 14 Emulation) ở Tablet 768x1024 px: Bố cục 2 cột thích ứng mượt cho `/recipes`, `/register` (so sánh 2 gói), `/contests`; không chồng lấp thanh điều hướng. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 28. NFR-COMPAT-0028 — Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0028 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Tablet 768x1024 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Safari trên iOS (iPhone 14 Emulation) (iOS WebKit touch + safe-area + date/cookie behavior) ở khung nhìn Tablet 768x1024 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Safari trên iOS (iPhone 14 Emulation)' với viewport `768x1024`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Safari trên iOS (iPhone 14 Emulation)' (iOS WebKit touch + safe-area + date/cookie behavior); viewport='768x1024'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Mobile Safari trên iOS (iPhone 14 Emulation) ở Tablet 768x1024 px: Bố cục 2 cột thích ứng mượt cho `/recipes`, `/register` (so sánh 2 gói), `/contests`; không chồng lấp thanh điều hướng. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 29. NFR-COMPAT-0029 — Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0029 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Desktop 1280x800 px — Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`) [NFR-COMPAT-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Safari trên iOS (iPhone 14 Emulation) (iOS WebKit touch + safe-area + date/cookie behavior) ở khung nhìn Desktop 1280x800 px: Zoom 100% chuẩn · WebSocket SignalR, Cookie `SameSite` & Định dạng UTC/USD (`NFR-LOC-01`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Safari trên iOS (iPhone 14 Emulation)' với viewport `1280x800`.<br>2. Thiết lập: zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Safari trên iOS (iPhone 14 Emulation)' (iOS WebKit touch + safe-area + date/cookie behavior); viewport='1280x800'; zoom=100%; kiểm tra toàn bộ luồng đọc, đăng nhập, bình chọn realtime, định dạng tiền `$10.00`/`$100.00 USD` và ngày giờ múi giờ trình duyệt |
| 8 | **Kết quả mong đợi** | Trên Mobile Safari trên iOS (iPhone 14 Emulation) ở Desktop 1280x800 px: Hiển thị đầy đủ hero 2 cột `/login`, lưới 3–4 cột `/recipes`, bảng quản trị rộng, typography serif/monospace sắc nét theo `luxury-tokens.css`. Ở tỷ lệ 100%: kết nối SignalR, cookie HttpOnly SameSite và hiển thị tiền tệ USD / ngày giờ local từ UTC hoạt động chuẩn xác. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |

### 30. NFR-COMPAT-0030 — Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NFR-COMPAT-0030 |
| 3 | **Tên kiểm thử** | Tương thích [Mobile Safari trên iOS (iPhone 14 Emulation)] · Desktop 1280x800 px — Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`) [NFR-COMPAT-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tương thích đa trình duyệt (`NFR-CMP-01`) trên Mobile Safari trên iOS (iPhone 14 Emulation) (iOS WebKit touch + safe-area + date/cookie behavior) ở khung nhìn Desktop 1280x800 px: Zoom 200% (`ACC-06`) · CSS Custom Properties, Flexbox/Grid Reflow, Video Embed & Bản in Dossier (`@media print`). |
| 5 | **Môi trường kiểm thử** | Playwright Multi-Engine Matrix (`Chromium`, `Firefox`, `WebKit`, `Pixel 7 Chrome Android`, `iPhone 14 Safari iOS`) trên cùng một bản build production `frontend/dist` qua Nginx + YARP Gateway (:8000); kiểm tra zoom 100% & 200%. |
| 6 | **Các bước thực hiện** | 1. Khởi chạy engine 'Mobile Safari trên iOS (iPhone 14 Emulation)' với viewport `1280x800`.<br>2. Thiết lập: zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ.<br>3. Duyệt qua `/`, `/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`, `/admin` và đối chiếu giao diện/console. |
| 7 | **Dữ liệu để kiểm thử** | browser='Mobile Safari trên iOS (iPhone 14 Emulation)' (iOS WebKit touch + safe-area + date/cookie behavior); viewport='1280x800'; zoom=200%; kiểm tra không cắt chữ, không mất nút CTA chính, video YouTube/MP4 giữ đúng tỷ lệ khung hình và chế độ In hiển thị watermark sạch sẽ |
| 8 | **Kết quả mong đợi** | Trên Mobile Safari trên iOS (iPhone 14 Emulation) ở Desktop 1280x800 px: Hiển thị đầy đủ hero 2 cột `/login`, lưới 3–4 cột `/recipes`, bảng quản trị rộng, typography serif/monospace sắc nét theo `luxury-tokens.css`. Ở tỷ lệ phóng đại 200%: lưới CSS tự động xuống dòng không che khuất nút CTA, khung video giữ đúng tỷ lệ 16:9 và bản in `@media print` dàn trang sạch. Nếu runner thiếu engine này thì đánh dấu `Blocked` kèm phiên bản môi trường thay vì báo `Pass` giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/02-srs-non-functional.md (NFR-CMP-01, NFR-LOC-01); srsdetails/files/05-srs-ui-ux.md; Playwright multi-browser config. |
