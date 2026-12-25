# 06-community — Bộ Test Case Chi Tiết Community - Feedback - Share

Tài liệu này là bộ sổ kiểm thử chi tiết dành cho **Community - Feedback - Share** (`services/community/`), tuân thủ đầy đủ **14 cột chuẩn QA** của dự án James Thew Culinary Atelier.

## 1. Tổng quan cấu trúc tệp trong thư mục `06-community`

- [06-community.xlsx](06-community.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **6 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [06-community.csv](06-community.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **700 test case** nối tiếp (`STT` 1..700) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc bộ chạy kiểm thử tự động.
- **6 tài liệu Markdown đặc tả chi tiết theo từng nhóm chức năng:**

| # | Mã nhóm | File chi tiết | Chức năng kiểm thử | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `COM-FEEDBACK` | [COM-FEEDBACK.md](COM-FEEDBACK.md) | Gửi feedback | **180** | 0 | 180 | 0 |
| 2 | `COM-ADMIN` | [COM-ADMIN.md](COM-ADMIN.md) | Quản lý feedback (Admin) | **140** | 0 | 140 | 0 |
| 3 | `COM-RATING` | [COM-RATING.md](COM-RATING.md) | Rating summary | **100** | 0 | 100 | 0 |
| 4 | `COM-COMMENT` | [COM-COMMENT.md](COM-COMMENT.md) | Bình luận công thức | **100** | 0 | 100 | 0 |
| 5 | `COM-SHARE` | [COM-SHARE.md](COM-SHARE.md) | Chia sẻ công thức | **100** | 0 | 100 | 0 |
| 6 | `COM-OUTBOX` | [COM-OUTBOX.md](COM-OUTBOX.md) | Community outbox/import | **80** | 0 | 80 | 0 |
| | **TỔNG** | | **Toàn bộ Community - Feedback - Share** | **700** | **0** | **700** | **0** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.
