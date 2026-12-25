# 13-nfr — Bộ Test Case Phi Chức Năng Toàn Hệ Thống (Security, Performance, Resilience, A11y, Compatibility)

Tài liệu này là bộ sổ kiểm thử phi chức năng (**Non-Functional Requirements**) cho toàn bộ nền tảng **James Thew Culinary Atelier**, đối chiếu trực tiếp giữa bộ đặc tả `srsdetails/files/02..05-srs-*.md`, mã nguồn thực tế (`.NET 10 + YARP + React + Docker Compose`) và các kịch bản tự động hóa (`tests/load-tests/k6-*.js`, `tests/performance/check-initial-bundle.mjs`) với đầy đủ **14 cột chuẩn QA**.

## 1. Tổng quan cấu trúc tệp trong thư mục `13-nfr`

- [13-nfr.xlsx](13-nfr.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **5 sheet phi chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [13-nfr.csv](13-nfr.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **320 test case** nối tiếp (`STT` 1..320) để nạp vào TestRail, Zephyr, Xray hoặc cổng kiểm định chất lượng release.
- **5 tài liệu Markdown đặc tả chi tiết theo từng miền chất lượng hệ thống:**

| # | Mã miền | File chi tiết | Phạm vi kiểm thử phi chức năng | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `NFR-SEC` | [NFR-SEC.md](NFR-SEC.md) | Bảo mật hệ thống (OWASP Top 10, STRIDE, SRS-03, JWT/Gateway Propagation, IDOR, PCI-DSS & SafeUrl) | **140** | 114 | 26 | 0 |
| 2 | `NFR-PERF` | [NFR-PERF.md](NFR-PERF.md) | Hiệu năng, Chịu tải k6 (`PERF-01..12`), Cache Redis Cold/Warm, Chống N+1 SQL & Ngân sách Bundle Gzip | **60** | 21 | 34 | 5 |
| 3 | `NFR-RES` | [NFR-RES.md](NFR-RES.md) | Khả năng chịu lỗi, Tiêm sự cố (Chaos/Fault Injection), Transactional Outbox, DLQ & Suy giảm êm ái | **50** | 32 | 18 | 0 |
| 4 | `NFR-A11Y` | [NFR-A11Y.md](NFR-A11Y.md) | Khả năng tiếp cận chuẩn WCAG 2.1 Mức AA (`ACC-01..07`), Điều hướng Bàn phím, Focus Trap & Reduced Motion | **40** | 30 | 10 | 0 |
| 5 | `NFR-COMPAT` | [NFR-COMPAT.md](NFR-COMPAT.md) | Tương thích đa trình duyệt, đa thiết bị (`NFR-CMP-01`), Khung nhìn `360/768/1280px`, Zoom `200%` & Bản địa hóa UTC/USD | **30** | 0 | 15 | 15 |
| | **TỔNG** | | **Toàn bộ Service 13 - Yêu cầu Phi Chức Năng (NFR)** | **320** | **197** | **103** | **20** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

Mọi dòng trong `.xlsx`, `.csv` và mọi bảng chi tiết trong 5 file `.md` đều tuân thủ chính xác 14 phần tử:
1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.

## 3. Các phát hiện Kiểm toán Bảo mật, Hiệu năng & Kiến trúc quan trọng từ Senior QA

1. **Lỗ hổng truyền lọt Header giả mạo `X-User-Id` & `X-User-Email` khi thiếu JWT trên `GatewayTokenPropagationMiddleware.cs` (dòng 71–80):** Gateway ghi đè `X-User-Role = GUEST` và `X-Subscription-Active = false`, nhưng chỉ gán `X-User-Id` và `X-User-Email` bên trong khối `if (!string.IsNullOrEmpty(userId))` mà **không gọi `context.Request.Headers.Remove(...)`** khi request không có JWT hợp lệ! Nếu bất kỳ microservice nội bộ nào đọc `X-User-Id` mà quên gắn `[Authorize]`, client bên ngoài có thể mạo danh `X-User-Id: 1` (`NFR-SEC-0015`, `0016`).
2. **Phơi bày `exception.Message` thô ra JSON ở môi trường Production trong `GlobalExceptionMiddleware.cs` (dòng 39–40 vs `SEC-ERR-01`):** Middleware hiện trả `new List<string> { exception.Message }` cho mọi lỗi `500`, có nguy cơ làm lộ tên bảng SQL hoặc thông tin hạ tầng nội bộ khi xảy ra lỗi không lường trước (`NFR-SEC-0119`..`0121`).
3. **Khoảng cách giữa Đặc tả `SRS-03` và Mã nguồn hiện tại (`SEC-AUTH-03`, `SEC-AUTH-04`, `SEC-INP-04`, `SEC-ABU-01`, `SEC-HDR-01`):**
   - Chính sách mật khẩu trên UI (`RegisterPage.jsx` L49, `ProfilePage.jsx` L157) đang yêu cầu `>= 6` ký tự thay vì `>= 8` ký tự có chữ hoa + chữ thường + số theo `SEC-AUTH-04` (`NFR-SEC-0128`..`0130`).
   - Giới hạn kích thước tệp trong `mediaUpload.js` dùng chung ngưỡng `100 MB` cho cả ảnh và video, trong khi `SEC-INP-04` quy định ảnh `<= 2 MB` (`NFR-SEC-0087`, `0088`).
   - Bộ test bao phủ đầy đủ các bài kiểm toán khóa tạm tài khoản 15 phút sau 5 lần sai (`SEC-AUTH-03`), Rate Limiting theo IP (`SEC-ABU-01`) và bộ HTTP Security Headers (`CSP`, `HSTS`, `X-Frame-Options`, `X-Content-Type-Options` — `SEC-HDR-01`).
4. **Đối chiếu Ngân sách Bundle JS Khởi đầu (`PERF-07` vs `check-initial-bundle.mjs`):** Đặc tả `04-srs-performance.md` đặt mục tiêu `<= 250 KB gzip`, trong khi script kiểm tra tự động `tests/performance/check-initial-bundle.mjs` (dòng 35) đặt ngưỡng fail build `maxInitialGzipBytes = 300_000` (`~293 KiB`) kèm kiểm tra bắt buộc `lazyChunkCount >= 1` (`NFR-PERF-0048`).
5. **Thiết kế Chịu lỗi Đa tầng Không Điểm Gãy Đơn (`NFR-RES`):** Nhờ Transactional Outbox trên SQL Server, projection cục bộ `UserEntitlements` trên Catalog và fallback SQL của `RedisVoteGuard`/`RedisCatalogCache`, hệ thống vẫn cho phép đọc bài Paid, bình chọn chống trùng và hoàn tất API ghi ngay cả khi `Redis`, `RabbitMQ` hoặc `billing-service` tạm thời gián đoạn (`NFR-RES-0011`..`0040`).

## 4. Tái tạo bộ file kiểm thử

Chạy từ thư mục `plans/test-cases/`:
```powershell
python generate-nfr-case-register.py
```
