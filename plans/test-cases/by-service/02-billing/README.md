# 02-billing — Bộ Test Case Chi Tiết Billing - Subscription

Tài liệu này là bộ sổ kiểm thử chi tiết dành cho **Billing - Subscription** (`services/billing/`), tuân thủ đầy đủ **14 cột chuẩn QA** của dự án James Thew Culinary Atelier.

## 1. Tổng quan cấu trúc tệp trong thư mục `02-billing`

- [02-billing.xlsx](02-billing.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **9 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [02-billing.csv](02-billing.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **900 test case** nối tiếp (`STT` 1..900) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc bộ chạy kiểm thử tự động.
- **9 tài liệu Markdown đặc tả chi tiết theo từng nhóm chức năng:**

| # | Mã nhóm | File chi tiết | Chức năng kiểm thử | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `BILL-CHECKOUT` | [BILL-CHECKOUT.md](BILL-CHECKOUT.md) | Checkout subscription | **180** | 0 | 180 | 0 |
| 2 | `BILL-AUTH` | [BILL-AUTH.md](BILL-AUTH.md) | Xác thực/phân quyền Billing | **80** | 80 | 0 | 0 |
| 3 | `BILL-IDEMP` | [BILL-IDEMP.md](BILL-IDEMP.md) | Idempotency checkout | **100** | 100 | 0 | 0 |
| 4 | `BILL-PROVIDER` | [BILL-PROVIDER.md](BILL-PROVIDER.md) | Tích hợp Payment provider | **120** | 120 | 0 | 0 |
| 5 | `BILL-SUB` | [BILL-SUB.md](BILL-SUB.md) | Trạng thái subscription | **80** | 0 | 80 | 0 |
| 6 | `BILL-HISTORY` | [BILL-HISTORY.md](BILL-HISTORY.md) | Lịch sử billing | **60** | 0 | 60 | 0 |
| 7 | `BILL-EXPIRY` | [BILL-EXPIRY.md](BILL-EXPIRY.md) | Hết hạn subscription | **100** | 100 | 0 | 0 |
| 8 | `BILL-OUTBOX` | [BILL-OUTBOX.md](BILL-OUTBOX.md) | Billing outbox/event | **80** | 0 | 80 | 0 |
| 9 | `BILL-IMPORT` | [BILL-IMPORT.md](BILL-IMPORT.md) | Import dữ liệu legacy Billing | **100** | 0 | 100 | 0 |
| | **TỔNG** | | **Toàn bộ Billing - Subscription** | **900** | **400** | **500** | **0** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.
