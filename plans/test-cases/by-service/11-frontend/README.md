# 11-frontend — Bộ Test Case Chi Tiết Frontend React SPA (Theo Trang)

Tài liệu này là bộ sổ kiểm thử chi tiết dành riêng cho ứng dụng **`frontend/src/`** (React 18 + Vite + React Router + Axios + SignalR + Firebase Web Push), được thiết kế trực tiếp từ mã nguồn dự án James Thew Culinary Atelier với đầy đủ **14 cột chuẩn QA**.

## 1. Tổng quan cấu trúc tệp trong thư mục `11-frontend`

- [11-frontend.xlsx](11-frontend.xlsx): Workbook Excel chuyên dụng gồm sheet dashboard `Tong hop` (công thức `COUNTIF`/`SUM` tự động cập nhật tiến độ Pass/Fail/Blocked/Untested) và **10 sheet chức năng** có khóa tiêu đề, bộ lọc và danh sách chọn (`Data Validation`).
- [11-frontend.csv](11-frontend.csv): Bảng CSV chuẩn UTF-8 BOM gồm toàn bộ **2,200 test case** nối tiếp (`STT` 1..2200) để nạp trực tiếp vào TestRail, Zephyr, Xray hoặc chạy tự động.
- **10 tài liệu Markdown đặc tả chi tiết theo từng trang & nhóm năng lực giao diện:**

| # | Mã nhóm | File chi tiết | Phạm vi trang & chức năng | Số case | Critical | Major | Minor |
|---:|---|---|---|---:|---:|---:|---:|
| 1 | `UI-LOGIN` | [UI-LOGIN.md](UI-LOGIN.md) | Trang đăng nhập `/login`, `AuthContext`, `ProtectedRoute` & Silent JWT Refresh | **250** | 114 | 118 | 18 |
| 2 | `UI-REGISTER` | [UI-REGISTER.md](UI-REGISTER.md) | Trang đăng ký `/register`, chọn gói Monthly/Yearly & thanh toán Mock Gateway | **250** | 139 | 78 | 33 |
| 3 | `UI-RECIPES` | [UI-RECIPES.md](UI-RECIPES.md) | Trang công thức `/recipes`, chi tiết `/recipes/:id`, tìm kiếm debounce, Free/Paid 30% & SafeUrl | **400** | 146 | 193 | 61 |
| 4 | `UI-TIPS` | [UI-TIPS.md](UI-TIPS.md) | Trang mẹo nấu ăn `/tips`, bộ lọc, phân trang & modal xem trước 30% | **180** | 78 | 93 | 9 |
| 5 | `UI-PROFILE` | [UI-PROFILE.md](UI-PROFILE.md) | Trang hồ sơ `/profile`, studio cá nhân `/my-recipes` & `/chef` | **180** | 120 | 50 | 10 |
| 6 | `UI-CONTEST` | [UI-CONTEST.md](UI-CONTEST.md) | Trang cuộc thi `/contests`, chi tiết `/contests/:id`, nộp bài, bình chọn & SignalR live vote | **200** | 100 | 85 | 15 |
| 7 | `UI-PUBLIC` | [UI-PUBLIC.md](UI-PUBLIC.md) | Trang công khai: `/announcements`, `/faqs`, `/feedback`, `/`, `404` & `403` | **180** | 45 | 81 | 54 |
| 8 | `UI-ADMIN` | [UI-ADMIN.md](UI-ADMIN.md) | Bảng quản trị `/admin` (8 tab), CRUD modal, phân trang, doanh thu 10/90 & quản lý thành viên | **180** | 116 | 64 | 0 |
| 9 | `UI-A11Y` | [UI-A11Y.md](UI-A11Y.md) | Responsive (`360/768/1280px`), bàn phím, Focus Trap (`useDialogAccessibility`), Reduced Motion & WCAG 2.1 AA | **200** | 75 | 95 | 30 |
| 10 | `UI-REALTIME` | [UI-REALTIME.md](UI-REALTIME.md) | Thông báo realtime (`NotificationDropdown`), SignalR, Firebase Web Push & Media Upload 3 bước | **180** | 104 | 68 | 8 |
| | **TỔNG** | | **Toàn bộ Service 11 - Frontend React SPA** | **2200** | **1037** | **925** | **238** |

## 2. Danh mục 14 trường thông tin trong mỗi Test Case

Mọi dòng trong `.xlsx`, `.csv` và mọi bảng chi tiết trong 10 file `.md` đều tuân thủ chính xác 14 phần tử:
1. **STT** · 2. **ID/Mã kiểm thử** · 3. **Tên kiểm thử** · 4. **Mô tả kiểm thử** · 5. **Môi trường kiểm thử** · 6. **Các bước thực hiện** · 7. **Dữ liệu để kiểm thử** · 8. **Kết quả mong đợi** · 9. **Kết quả thực tế** · 10. **Đánh giá (Pass / Fail / Blocked / Untested)** · 11. **Mức độ ưu tiên (Critical / Major / Minor)** · 12. **Người thực hiện** · 13. **Ngày thực hiện** · 14. **Ghi chú**.

## 3. Các phát hiện Kiểm toán Mã nguồn & Rủi ro Frontend từ Senior QA trên `frontend/src/`

1. **Thu hồi phiên phía server khi đăng xuất (`AuthContext.jsx` dòng 57–63):** Hàm `logout()` hiện chỉ gọi `unregisterCurrentWebPushToken(activeToken)` và xóa `localStorage.jamesthew_token`, **chưa gọi `POST /api/auth/logout`** để thu hồi HttpOnly refresh token cookie ở Identity service (`UI-LOGIN-0170`).
2. **Đồng bộ trạng thái AuthContext khi Silent Refresh thất bại (`api.js` dòng 99):** Khi refresh token bị từ chối, interceptor xóa `localStorage.jamesthew_token` nhưng không phát sự kiện reset state trong `AuthContext`, khiến Navbar có thể vẫn hiển thị trạng thái đã đăng nhập cho tới khi tải lại trang (`UI-LOGIN-0171`).
3. **Gọi dư `GET /api/auth/me` ngay sau `login()` / `register()` (`AuthContext.jsx` dòng 31):** `useEffect(..., [token])` chạy lại mỗi khi `setToken(jwtToken)` được gọi, dù `login()` và `register()` vừa nhận đủ `userData` từ response (`UI-LOGIN-0172`).
4. **Race condition giữa `useEffect` auto-redirect và `returnLocation` trên `LoginPage.jsx` (dòng 17–23 & 44–47):** Khi `ADMIN` hoặc `CHEF` đăng nhập từ một `returnLocation` hợp lệ (ví dụ `/recipes/501`), `useEffect` theo dõi `isAuthenticated && isAdmin/isChef` có thể ghi đè điều hướng về `/admin` hoặc `/chef`; ngược lại `MEMBER` đã đăng nhập mở `/login` không bị tự động redirect (`UI-LOGIN-0091`..`0095`).
5. **Chặn Open Redirect dùng dấu backslash `/\evil.example` (`LoginPage.jsx` dòng 28–29 & `RegisterPage.jsx` dòng 61):** Hai trang auth chỉ kiểm tra `startsWith('/') && !startsWith('//')`, chưa tái sử dụng helper `getSafeInternalPath` trong `safeUrl.js` (vốn chặn thêm ký tự `\` và control chars `< 0x20`).
6. **Đồng bộ tab khi chuyển SPA route `/recipes` <-> `/tips` (`RecipesPage.jsx` dòng 31):** `const [activeTab, setActiveTab] = useState(initialTab)` không có `useEffect` đồng bộ lại khi prop `initialTab` đổi giữa 2 route cùng dùng chung `RecipesPage` (`UI-RECIPES-0024`, `UI-TIPS-0018`).
7. **Thiếu dependency `isAuthenticated` trên `RecipeDetailPage.jsx` (dòng 64):** `useEffect(..., [id])` không chạy lại nếu trạng thái đăng nhập hydrate xong sau khi trang chi tiết đã mount, có thể khiến thành viên vẫn thấy bản xem trước 30% cho đến khi tải lại trang (`UI-RECIPES-0127`).
8. **Accessibility form & accordion (`FeedbackPage.jsx` dòng 120–156 & `FaqPage.jsx` dòng 151–160):** Các thẻ `<label>` trên `FeedbackPage` chưa gắn `htmlFor`/`id` liên kết với input/textarea; nút accordion trên `FaqPage` nên bổ sung `aria-expanded` và `aria-controls` đầy đủ theo chuẩn WAI-ARIA (`UI-PUBLIC-0126`, `UI-PUBLIC-0071`).

## 4. Tái tạo bộ file kiểm thử

Chạy từ thư mục `plans/test-cases/`:
```powershell
python generate-frontend-case-register.py
```
