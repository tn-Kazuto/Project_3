# 04-catalog — Bộ Test Case Chi Tiết Catalog - Recipe - Tip

Tài liệu này là bộ sổ kiểm thử chi tiết dành cho **Catalog - Recipe - Tip** (`services/catalog/`), tuân thủ đầy đủ **14 cột chuẩn QA** của dự án James Thew Culinary Atelier.

## 1. Tổng quan cấu trúc tệp trong thư mục `04-catalog`

- [04-catalog.xlsx](04-catalog.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **9 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [04-catalog.csv](04-catalog.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **1300 test case** nối tiếp (`STT` 1..1300) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc bộ chạy kiểm thử tự động.
- **9 tài liệu Markdown đặc tả chi tiết theo từng nhóm chức năng:**

| # | Mã nhóm | File chi tiết | Chức năng kiểm thử | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `CAT-RECIPE` | [CAT-RECIPE.md](CAT-RECIPE.md) | CRUD công thức (Recipe) | **220** | 88 | 132 | 0 |
| 2 | `CAT-TIP` | [CAT-TIP.md](CAT-TIP.md) | CRUD mẹo (Tip) | **180** | 80 | 100 | 0 |
| 3 | `CAT-ACCESS` | [CAT-ACCESS.md](CAT-ACCESS.md) | Quyền xem nội dung Free/Paid | **180** | 180 | 0 | 0 |
| 4 | `CAT-QUERY` | [CAT-QUERY.md](CAT-QUERY.md) | Tìm kiếm, lọc, phân trang | **120** | 0 | 120 | 0 |
| 5 | `CAT-LOOKUP` | [CAT-LOOKUP.md](CAT-LOOKUP.md) | Danh mục/lookup | **80** | 0 | 80 | 0 |
| 6 | `CAT-CACHE` | [CAT-CACHE.md](CAT-CACHE.md) | Cache Redis | **180** | 24 | 156 | 0 |
| 7 | `CAT-ROUTE` | [CAT-ROUTE.md](CAT-ROUTE.md) | Route và versioning | **50** | 0 | 50 | 0 |
| 8 | `CAT-EVENT` | [CAT-EVENT.md](CAT-EVENT.md) | Catalog outbox/event | **150** | 90 | 60 | 0 |
| 9 | `CAT-IMPORT` | [CAT-IMPORT.md](CAT-IMPORT.md) | Import dữ liệu legacy Catalog | **140** | 100 | 40 | 0 |
| | **TỔNG** | | **Toàn bộ Catalog - Recipe - Tip** | **1300** | **562** | **738** | **0** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.
