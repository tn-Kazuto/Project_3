# 03-payment — Bộ Test Case Chi Tiết Payment

Tài liệu này là bộ sổ kiểm thử chi tiết dành cho **Payment** (`services/payment/`), tuân thủ đầy đủ **14 cột chuẩn QA** của dự án James Thew Culinary Atelier.

## 1. Tổng quan cấu trúc tệp trong thư mục `03-payment`

- [03-payment.xlsx](03-payment.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **8 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [03-payment.csv](03-payment.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **450 test case** nối tiếp (`STT` 1..450) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc bộ chạy kiểm thử tự động.
- **8 tài liệu Markdown đặc tả chi tiết theo từng nhóm chức năng:**

| # | Mã nhóm | File chi tiết | Chức năng kiểm thử | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `PAY-AUTH` | [PAY-AUTH.md](PAY-AUTH.md) | Xác thực service Payment | **80** | 80 | 0 | 0 |
| 2 | `PAY-AMOUNT` | [PAY-AMOUNT.md](PAY-AMOUNT.md) | Kiểm tra số tiền | **100** | 100 | 0 | 0 |
| 3 | `PAY-CARD` | [PAY-CARD.md](PAY-CARD.md) | Kiểm tra thẻ | **60** | 60 | 0 | 0 |
| 4 | `PAY-IDEMP` | [PAY-IDEMP.md](PAY-IDEMP.md) | Idempotency thanh toán | **70** | 70 | 0 | 0 |
| 5 | `PAY-HISTORY` | [PAY-HISTORY.md](PAY-HISTORY.md) | Lịch sử thanh toán | **60** | 0 | 60 | 0 |
| 6 | `PAY-PRIVACY` | [PAY-PRIVACY.md](PAY-PRIVACY.md) | Bảo mật dữ liệu thẻ | **30** | 30 | 0 | 0 |
| 7 | `PAY-IMPORT` | [PAY-IMPORT.md](PAY-IMPORT.md) | Import dữ liệu legacy Payment | **40** | 0 | 40 | 0 |
| 8 | `PAY-STARTUP` | [PAY-STARTUP.md](PAY-STARTUP.md) | Khởi động service Payment | **10** | 0 | 10 | 0 |
| | **TỔNG** | | **Toàn bộ Payment** | **450** | **340** | **110** | **0** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.
