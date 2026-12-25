# 05-contest — Bộ Test Case Chi Tiết Contest - Announcement

Tài liệu này là bộ sổ kiểm thử chi tiết dành cho **Contest - Announcement** (`services/contest/`), tuân thủ đầy đủ **14 cột chuẩn QA** của dự án James Thew Culinary Atelier.

## 1. Tổng quan cấu trúc tệp trong thư mục `05-contest`

- [05-contest.xlsx](05-contest.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **6 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [05-contest.csv](05-contest.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **900 test case** nối tiếp (`STT` 1..900) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc bộ chạy kiểm thử tự động.
- **6 tài liệu Markdown đặc tả chi tiết theo từng nhóm chức năng:**

| # | Mã nhóm | File chi tiết | Chức năng kiểm thử | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `CON-READ` | [CON-READ.md](CON-READ.md) | Đọc danh sách/chi tiết contest | **120** | 0 | 120 | 0 |
| 2 | `CON-MGMT` | [CON-MGMT.md](CON-MGMT.md) | Tạo/xóa contest (Admin) | **120** | 120 | 0 | 0 |
| 3 | `CON-ENTRY` | [CON-ENTRY.md](CON-ENTRY.md) | Nộp bài thi | **180** | 0 | 180 | 0 |
| 4 | `CON-VOTE` | [CON-VOTE.md](CON-VOTE.md) | Bình chọn và chống vote trùng | **180** | 180 | 0 | 0 |
| 5 | `CON-WINNER` | [CON-WINNER.md](CON-WINNER.md) | Chọn winner và announcement | **150** | 150 | 0 | 0 |
| 6 | `CON-EVENT` | [CON-EVENT.md](CON-EVENT.md) | Contest import/outbox/event | **150** | 0 | 150 | 0 |
| | **TỔNG** | | **Toàn bộ Contest - Announcement** | **900** | **450** | **450** | **0** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.
