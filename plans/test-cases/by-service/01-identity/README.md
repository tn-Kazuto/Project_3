# 01-identity — Bộ Test Case Chi Tiết Identity - Auth - Users (backend)

Tài liệu này là bộ sổ kiểm thử chi tiết dành cho **Identity - Auth - Users (backend)** (`backend/`), tuân thủ đầy đủ **14 cột chuẩn QA** của dự án James Thew Culinary Atelier.

## 1. Tổng quan cấu trúc tệp trong thư mục `01-identity`

- [01-identity.xlsx](01-identity.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **10 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [01-identity.csv](01-identity.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **1200 test case** nối tiếp (`STT` 1..1200) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc bộ chạy kiểm thử tự động.
- **10 tài liệu Markdown đặc tả chi tiết theo từng nhóm chức năng:**

| # | Mã nhóm | File chi tiết | Chức năng kiểm thử | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `ID-REG` | [ID-REG.md](ID-REG.md) | Đăng ký tài khoản + checkout gói | **150** | 74 | 50 | 26 |
| 2 | `ID-LOGIN` | [ID-LOGIN.md](ID-LOGIN.md) | Đăng nhập | **120** | 64 | 56 | 0 |
| 3 | `ID-TOKEN` | [ID-TOKEN.md](ID-TOKEN.md) | Refresh token, rotation, logout | **180** | 140 | 40 | 0 |
| 4 | `ID-AUTHZ` | [ID-AUTHZ.md](ID-AUTHZ.md) | Phân quyền theo role/JWT | **180** | 180 | 0 | 0 |
| 5 | `ID-PROF` | [ID-PROF.md](ID-PROF.md) | Hồ sơ người dùng | **100** | 0 | 100 | 0 |
| 6 | `ID-PWD` | [ID-PWD.md](ID-PWD.md) | Đổi mật khẩu | **100** | 0 | 100 | 0 |
| 7 | `ID-RENEW` | [ID-RENEW.md](ID-RENEW.md) | Gia hạn gói thành viên | **120** | 0 | 120 | 0 |
| 8 | `ID-ADMIN` | [ID-ADMIN.md](ID-ADMIN.md) | Quản trị người dùng (Admin) | **120** | 40 | 80 | 0 |
| 9 | `ID-REVENUE` | [ID-REVENUE.md](ID-REVENUE.md) | Báo cáo doanh thu | **70** | 0 | 70 | 0 |
| 10 | `ID-SEED` | [ID-SEED.md](ID-SEED.md) | Seed dữ liệu và khởi động | **60** | 60 | 0 | 0 |
| | **TỔNG** | | **Toàn bộ Identity - Auth - Users (backend)** | **1200** | **558** | **616** | **26** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.
