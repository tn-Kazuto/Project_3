# 07-media — Bộ Test Case Chi Tiết Media Upload

Tài liệu này là bộ sổ kiểm thử chi tiết dành cho **Media Upload** (`services/media/`), tuân thủ đầy đủ **14 cột chuẩn QA** của dự án James Thew Culinary Atelier.

## 1. Tổng quan cấu trúc tệp trong thư mục `07-media`

- [07-media.xlsx](07-media.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **5 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [07-media.csv](07-media.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **500 test case** nối tiếp (`STT` 1..500) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc bộ chạy kiểm thử tự động.
- **5 tài liệu Markdown đặc tả chi tiết theo từng nhóm chức năng:**

| # | Mã nhóm | File chi tiết | Chức năng kiểm thử | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `MED-TICKET` | [MED-TICKET.md](MED-TICKET.md) | Tạo upload ticket | **100** | 100 | 0 | 0 |
| 2 | `MED-MIME` | [MED-MIME.md](MED-MIME.md) | Ma trận MIME type | **120** | 0 | 120 | 0 |
| 3 | `MED-BOUNDARY` | [MED-BOUNDARY.md](MED-BOUNDARY.md) | Biên tên file/size/kind | **100** | 0 | 100 | 0 |
| 4 | `MED-COMPLETE` | [MED-COMPLETE.md](MED-COMPLETE.md) | Hoàn tất upload | **120** | 120 | 0 | 0 |
| 5 | `MED-OPS` | [MED-OPS.md](MED-OPS.md) | Health/persistence/outbox Media | **60** | 0 | 60 | 0 |
| | **TỔNG** | | **Toàn bộ Media Upload** | **500** | **220** | **280** | **0** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.
