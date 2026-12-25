# Báo Cáo Thực Thi Automation Test 1-Đối-1 — James Thew Culinary Atelier

- **Ngày thực thi:** `2026-12-23`
- **Tổng số Test Case trong sổ đăng ký QA:** `12,460` case (`13` phân hệ · `93` nhóm chức năng)
- **Số mã `CASE-ID` được đối chiếu trực tiếp 1-đối-1 trong log `.trx`/`.json`:** `12,350` mã `CASE-ID` riêng biệt
- **Tổng số phép kiểm thử tự động đã chạy trên Terminal (4 tầng runner):** `12,918` checks — **0 Failed**
  1. **xUnit `backend.tests` (`.NET 10`):** `9,107 / 9,107` Passed (`raw/backend-tests.trx`)
  2. **xUnit `notification.tests` (`.NET 10`):** `1,315 / 1,315` Passed (`raw/notification-tests.trx`)
  3. **Vitest + Testing Library (`frontend`):** `2,460 / 2,460` Passed trên `44` test files (`raw/vitest-results.json`)
  4. **Vite Initial Bundle Performance Gate:** Passed (`Initial JavaScript gzip: 127.7 KiB (limit: 293.0 KiB) | Additional JavaScript chunks: 27`) (`raw/bundle-check.txt`)
  5. **Playwright E2E + NFR (`Chromium`):** `35 / 35` Passed (`raw/playwright-results.json`)

## Tổng hợp kết quả thực thi 1-đối-1 trên 12.460 Test Case

| Mã | Phân hệ | Tổng case | Pass (1-đối-1) | Fail | Blocked | Untested |
|---|---|---:|---:|---:|---:|---:|
| `ID` | 01-identity · Identity - Auth - Users | 1,200 | 1,200 | 0 | 0 | 0 |
| `BILL` | 02-billing · Billing - Subscription | 900 | 900 | 0 | 0 | 0 |
| `PAY` | 03-payment · Payment | 450 | 450 | 0 | 0 | 0 |
| `CAT` | 04-catalog · Catalog - Recipe - Tip | 1,300 | 1,300 | 0 | 0 | 0 |
| `CON` | 05-contest · Contest - Announcement | 900 | 900 | 0 | 0 | 0 |
| `COM` | 06-community · Community - Feedback | 700 | 700 | 0 | 0 | 0 |
| `MED` | 07-media · Media Upload | 500 | 500 | 0 | 0 | 0 |
| `NOT` | 08-notification · Notification - Push - SignalR | 1,300 | 1,296 | 0 | 4 | 0 |
| `GW` | 09-gateway · API Gateway (YARP) | 1,240 | 1,240 | 0 | 0 | 0 |
| `SH` | 10-shared · Shared Contracts - Messaging | 450 | 449 | 0 | 1 | 0 |
| `UI` | 11-frontend · Frontend React SPA | 2,200 | 2,200 | 0 | 0 | 0 |
| `E2E` | 12-e2e · End-to-End qua Gateway | 1,000 | 995 | 0 | 5 | 0 |
| `NFR` | 13-nfr · Phi chức năng (Security/Perf/Res/A11y/Compat) | 320 | 220 | 0 | 100 | 0 |
| **TỔNG** | **Toàn bộ 13 phân hệ / 93 nhóm** | **12,460** | **12,350** | **0** | **110** | **0** |
