# NFR-A11Y — Khả năng tiếp cận chuẩn WCAG 2.1 Mức AA (`ACC-01..07`), Điều hướng Bàn phím, Focus Trap & Reduced Motion

- **Service / Miền kiểm thử:** `13-nfr` — Kiểm thử Phi Chức Năng Toàn Hệ Thống (Security · Performance · Resilience · Accessibility · Compatibility)
- **Thành phần & Công cụ liên quan:** `useDialogAccessibility`, `LoginPage`, `RegisterPage`, `RecipesPage`, `RecipeDetailPage`, `ContestsPage`, `luxury-tokens.css`
- **Đặc tả SRS & Mã nguồn đối chiếu:** `srsdetails/files/05-srs-ui-ux.md`, `srsdetails/files/02-srs-non-functional.md`, `AGENTS.md` §6, `frontend/src/hooks/useDialogAccessibility.js`
- **Fixture & Cấu hình chuẩn:** 5 luồng trọng yếu (`/login`, `/register`, `/recipes`, `/recipes/501`, `/contests`) trên Desktop Keyboard-Only và Mobile Screen-Reader Tree kèm kiểm toán tự động `@axe-core/playwright`.
- **Tổng số test case:** **40** (`Critical`: 30 · `Major`: 10 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường chuẩn hóa.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NFR-A11Y-0001` | WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0001] | Critical | Untested |
| 2 | `NFR-A11Y-0002` | WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0002] | Critical | Untested |
| 3 | `NFR-A11Y-0003` | WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0003] | Critical | Untested |
| 4 | `NFR-A11Y-0004` | WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0004] | Critical | Untested |
| 5 | `NFR-A11Y-0005` | WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0005] | Critical | Untested |
| 6 | `NFR-A11Y-0006` | WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0006] | Critical | Untested |
| 7 | `NFR-A11Y-0007` | WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0007] | Major | Untested |
| 8 | `NFR-A11Y-0008` | WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0008] | Major | Untested |
| 9 | `NFR-A11Y-0009` | WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0009] | Critical | Untested |
| 10 | `NFR-A11Y-0010` | WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0010] | Critical | Untested |
| 11 | `NFR-A11Y-0011` | WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0011] | Critical | Untested |
| 12 | `NFR-A11Y-0012` | WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0012] | Critical | Untested |
| 13 | `NFR-A11Y-0013` | WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0013] | Critical | Untested |
| 14 | `NFR-A11Y-0014` | WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0014] | Critical | Untested |
| 15 | `NFR-A11Y-0015` | WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0015] | Major | Untested |
| 16 | `NFR-A11Y-0016` | WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0016] | Major | Untested |
| 17 | `NFR-A11Y-0017` | WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0017] | Critical | Untested |
| 18 | `NFR-A11Y-0018` | WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0018] | Critical | Untested |
| 19 | `NFR-A11Y-0019` | WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0019] | Critical | Untested |
| 20 | `NFR-A11Y-0020` | WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0020] | Critical | Untested |
| 21 | `NFR-A11Y-0021` | WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0021] | Critical | Untested |
| 22 | `NFR-A11Y-0022` | WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0022] | Critical | Untested |
| 23 | `NFR-A11Y-0023` | WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0023] | Major | Untested |
| 24 | `NFR-A11Y-0024` | WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0024] | Major | Untested |
| 25 | `NFR-A11Y-0025` | WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0025] | Critical | Untested |
| 26 | `NFR-A11Y-0026` | WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0026] | Critical | Untested |
| 27 | `NFR-A11Y-0027` | WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0027] | Critical | Untested |
| 28 | `NFR-A11Y-0028` | WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0028] | Critical | Untested |
| 29 | `NFR-A11Y-0029` | WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0029] | Critical | Untested |
| 30 | `NFR-A11Y-0030` | WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0030] | Critical | Untested |
| 31 | `NFR-A11Y-0031` | WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0031] | Major | Untested |
| 32 | `NFR-A11Y-0032` | WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0032] | Major | Untested |
| 33 | `NFR-A11Y-0033` | WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0033] | Critical | Untested |
| 34 | `NFR-A11Y-0034` | WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0034] | Critical | Untested |
| 35 | `NFR-A11Y-0035` | WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0035] | Critical | Untested |
| 36 | `NFR-A11Y-0036` | WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0036] | Critical | Untested |
| 37 | `NFR-A11Y-0037` | WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0037] | Critical | Untested |
| 38 | `NFR-A11Y-0038` | WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0038] | Critical | Untested |
| 39 | `NFR-A11Y-0039` | WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0039] | Major | Untested |
| 40 | `NFR-A11Y-0040` | WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0040] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NFR-A11Y-0001 — WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0001 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu (Desktop Browser · Keyboard-Only Navigation): ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; mode='1280x800; pointer disabled; keyboard + axe-core'; Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space` |
| 8 | **Kết quả mong đợi** | Trên `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu): Thứ tự focus đi đúng luồng thị giác; vòng sáng focus luôn nhìn thấy rõ trên cả nền sáng và nền tối Atelier; mọi thao tác chính thực hiện được mà không cần chuột. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 2. NFR-A11Y-0002 — WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0002 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space` |
| 8 | **Kết quả mong đợi** | Trên `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu): Thứ tự focus đi đúng luồng thị giác; vòng sáng focus luôn nhìn thấy rõ trên cả nền sáng và nền tối Atelier; mọi thao tác chính thực hiện được mà không cần chuột. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 3. NFR-A11Y-0003 — WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0003 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu (Desktop Browser · Keyboard-Only Navigation): ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; mode='1280x800; pointer disabled; keyboard + axe-core'; Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape` |
| 8 | **Kết quả mong đợi** | Trên `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu): Focus bị giữ chặt bên trong hộp thoại khi đang mở và tự động trả về đúng phần tử kích hoạt ban đầu ngay sau khi đóng bằng `Escape`. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 4. NFR-A11Y-0004 — WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0004 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape` |
| 8 | **Kết quả mong đợi** | Trên `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu): Focus bị giữ chặt bên trong hộp thoại khi đang mở và tự động trả về đúng phần tử kích hoạt ban đầu ngay sau khi đóng bằng `Escape`. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 5. NFR-A11Y-0005 — WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0005 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu (Desktop Browser · Keyboard-Only Navigation): ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; mode='1280x800; pointer disabled; keyboard + axe-core'; Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu): 100% ô nhập có Accessible Name hợp lệ; thông báo lỗi đọc tự động qua `role='alert'` hoặc `aria-describedby` (như `#confirm-hint` trên `/register`); mọi ảnh món ăn có `alt` mô tả, ảnh trang trí `alt=''`. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 6. NFR-A11Y-0006 — WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0006 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu): 100% ô nhập có Accessible Name hợp lệ; thông báo lỗi đọc tự động qua `role='alert'` hoặc `aria-describedby` (như `#confirm-hint` trên `/register`); mọi ảnh món ăn có `alt` mô tả, ảnh trang trí `alt=''`. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 7. NFR-A11Y-0007 — WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0007 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/login] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu (Desktop Browser · Keyboard-Only Navigation): ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; mode='1280x800; pointer disabled; keyboard + axe-core'; Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu): Tỷ lệ tương phản chữ thường >= 4.5:1, chữ lớn/UI >= 3:1; các badge `Free`/`Members`/`Open`/`Closed`/`Winner` luôn kèm chữ hoặc biểu tượng; hiệu ứng chuyển động không cần thiết được triệt tiêu mà không làm ẩn nội dung. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 8. NFR-A11Y-0008 — WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0008 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/login] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/login` (Luồng Đăng nhập & Chuyển đổi Ẩn/Hiện Mật khẩu): Tỷ lệ tương phản chữ thường >= 4.5:1, chữ lớn/UI >= 3:1; các badge `Free`/`Members`/`Open`/`Closed`/`Winner` luôn kèm chữ hoặc biểu tượng; hiệu ứng chuyển động không cần thiết được triệt tiêu mà không làm ẩn nội dung. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 9. NFR-A11Y-0009 — WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0009 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán (Desktop Browser · Keyboard-Only Navigation): ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; mode='1280x800; pointer disabled; keyboard + axe-core'; Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space` |
| 8 | **Kết quả mong đợi** | Trên `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán): Thứ tự focus đi đúng luồng thị giác; vòng sáng focus luôn nhìn thấy rõ trên cả nền sáng và nền tối Atelier; mọi thao tác chính thực hiện được mà không cần chuột. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 10. NFR-A11Y-0010 — WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0010 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space` |
| 8 | **Kết quả mong đợi** | Trên `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán): Thứ tự focus đi đúng luồng thị giác; vòng sáng focus luôn nhìn thấy rõ trên cả nền sáng và nền tối Atelier; mọi thao tác chính thực hiện được mà không cần chuột. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 11. NFR-A11Y-0011 — WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0011 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán (Desktop Browser · Keyboard-Only Navigation): ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; mode='1280x800; pointer disabled; keyboard + axe-core'; Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape` |
| 8 | **Kết quả mong đợi** | Trên `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán): Focus bị giữ chặt bên trong hộp thoại khi đang mở và tự động trả về đúng phần tử kích hoạt ban đầu ngay sau khi đóng bằng `Escape`. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 12. NFR-A11Y-0012 — WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0012 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape` |
| 8 | **Kết quả mong đợi** | Trên `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán): Focus bị giữ chặt bên trong hộp thoại khi đang mở và tự động trả về đúng phần tử kích hoạt ban đầu ngay sau khi đóng bằng `Escape`. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 13. NFR-A11Y-0013 — WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0013 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán (Desktop Browser · Keyboard-Only Navigation): ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; mode='1280x800; pointer disabled; keyboard + axe-core'; Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán): 100% ô nhập có Accessible Name hợp lệ; thông báo lỗi đọc tự động qua `role='alert'` hoặc `aria-describedby` (như `#confirm-hint` trên `/register`); mọi ảnh món ăn có `alt` mô tả, ảnh trang trí `alt=''`. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 14. NFR-A11Y-0014 — WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0014 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán): 100% ô nhập có Accessible Name hợp lệ; thông báo lỗi đọc tự động qua `role='alert'` hoặc `aria-describedby` (như `#confirm-hint` trên `/register`); mọi ảnh món ăn có `alt` mô tả, ảnh trang trí `alt=''`. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 15. NFR-A11Y-0015 — WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0015 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/register] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán (Desktop Browser · Keyboard-Only Navigation): ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; mode='1280x800; pointer disabled; keyboard + axe-core'; Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán): Tỷ lệ tương phản chữ thường >= 4.5:1, chữ lớn/UI >= 3:1; các badge `Free`/`Members`/`Open`/`Closed`/`Winner` luôn kèm chữ hoặc biểu tượng; hiệu ứng chuyển động không cần thiết được triệt tiêu mà không làm ẩn nội dung. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 16. NFR-A11Y-0016 — WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0016 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/register] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/register` (Luồng Đăng ký, Chọn Gói Hội viên (`aria-pressed`) & Thanh toán): Tỷ lệ tương phản chữ thường >= 4.5:1, chữ lớn/UI >= 3:1; các badge `Free`/`Members`/`Open`/`Closed`/`Winner` luôn kèm chữ hoặc biểu tượng; hiệu ứng chuyển động không cần thiết được triệt tiêu mà không làm ẩn nội dung. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 17. NFR-A11Y-0017 — WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0017 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang (Desktop Browser · Keyboard-Only Navigation): ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; mode='1280x800; pointer disabled; keyboard + axe-core'; Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space` |
| 8 | **Kết quả mong đợi** | Trên `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang): Thứ tự focus đi đúng luồng thị giác; vòng sáng focus luôn nhìn thấy rõ trên cả nền sáng và nền tối Atelier; mọi thao tác chính thực hiện được mà không cần chuột. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 18. NFR-A11Y-0018 — WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0018 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space` |
| 8 | **Kết quả mong đợi** | Trên `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang): Thứ tự focus đi đúng luồng thị giác; vòng sáng focus luôn nhìn thấy rõ trên cả nền sáng và nền tối Atelier; mọi thao tác chính thực hiện được mà không cần chuột. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 19. NFR-A11Y-0019 — WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0019 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang (Desktop Browser · Keyboard-Only Navigation): ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; mode='1280x800; pointer disabled; keyboard + axe-core'; Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape` |
| 8 | **Kết quả mong đợi** | Trên `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang): Focus bị giữ chặt bên trong hộp thoại khi đang mở và tự động trả về đúng phần tử kích hoạt ban đầu ngay sau khi đóng bằng `Escape`. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 20. NFR-A11Y-0020 — WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0020 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape` |
| 8 | **Kết quả mong đợi** | Trên `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang): Focus bị giữ chặt bên trong hộp thoại khi đang mở và tự động trả về đúng phần tử kích hoạt ban đầu ngay sau khi đóng bằng `Escape`. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 21. NFR-A11Y-0021 — WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0021 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang (Desktop Browser · Keyboard-Only Navigation): ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; mode='1280x800; pointer disabled; keyboard + axe-core'; Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang): 100% ô nhập có Accessible Name hợp lệ; thông báo lỗi đọc tự động qua `role='alert'` hoặc `aria-describedby` (như `#confirm-hint` trên `/register`); mọi ảnh món ăn có `alt` mô tả, ảnh trang trí `alt=''`. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 22. NFR-A11Y-0022 — WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0022 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang): 100% ô nhập có Accessible Name hợp lệ; thông báo lỗi đọc tự động qua `role='alert'` hoặc `aria-describedby` (như `#confirm-hint` trên `/register`); mọi ảnh món ăn có `alt` mô tả, ảnh trang trí `alt=''`. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 23. NFR-A11Y-0023 — WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0023 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang (Desktop Browser · Keyboard-Only Navigation): ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; mode='1280x800; pointer disabled; keyboard + axe-core'; Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang): Tỷ lệ tương phản chữ thường >= 4.5:1, chữ lớn/UI >= 3:1; các badge `Free`/`Members`/`Open`/`Closed`/`Winner` luôn kèm chữ hoặc biểu tượng; hiệu ứng chuyển động không cần thiết được triệt tiêu mà không làm ẩn nội dung. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 24. NFR-A11Y-0024 — WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0024 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/recipes` (Thư viện Công thức, Bộ lọc Danh mục/Tier/Format & Phân trang): Tỷ lệ tương phản chữ thường >= 4.5:1, chữ lớn/UI >= 3:1; các badge `Free`/`Members`/`Open`/`Closed`/`Winner` luôn kèm chữ hoặc biểu tượng; hiệu ứng chuyển động không cần thiết được triệt tiêu mà không làm ẩn nội dung. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 25. NFR-A11Y-0025 — WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0025 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá (Desktop Browser · Keyboard-Only Navigation): ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; mode='1280x800; pointer disabled; keyboard + axe-core'; Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space` |
| 8 | **Kết quả mong đợi** | Trên `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá): Thứ tự focus đi đúng luồng thị giác; vòng sáng focus luôn nhìn thấy rõ trên cả nền sáng và nền tối Atelier; mọi thao tác chính thực hiện được mà không cần chuột. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 26. NFR-A11Y-0026 — WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0026 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space` |
| 8 | **Kết quả mong đợi** | Trên `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá): Thứ tự focus đi đúng luồng thị giác; vòng sáng focus luôn nhìn thấy rõ trên cả nền sáng và nền tối Atelier; mọi thao tác chính thực hiện được mà không cần chuột. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 27. NFR-A11Y-0027 — WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0027 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá (Desktop Browser · Keyboard-Only Navigation): ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; mode='1280x800; pointer disabled; keyboard + axe-core'; Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape` |
| 8 | **Kết quả mong đợi** | Trên `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá): Focus bị giữ chặt bên trong hộp thoại khi đang mở và tự động trả về đúng phần tử kích hoạt ban đầu ngay sau khi đóng bằng `Escape`. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 28. NFR-A11Y-0028 — WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0028 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape` |
| 8 | **Kết quả mong đợi** | Trên `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá): Focus bị giữ chặt bên trong hộp thoại khi đang mở và tự động trả về đúng phần tử kích hoạt ban đầu ngay sau khi đóng bằng `Escape`. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 29. NFR-A11Y-0029 — WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0029 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá (Desktop Browser · Keyboard-Only Navigation): ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; mode='1280x800; pointer disabled; keyboard + axe-core'; Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá): 100% ô nhập có Accessible Name hợp lệ; thông báo lỗi đọc tự động qua `role='alert'` hoặc `aria-describedby` (như `#confirm-hint` trên `/register`); mọi ảnh món ăn có `alt` mô tả, ảnh trang trí `alt=''`. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 30. NFR-A11Y-0030 — WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0030 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá): 100% ô nhập có Accessible Name hợp lệ; thông báo lỗi đọc tự động qua `role='alert'` hoặc `aria-describedby` (như `#confirm-hint` trên `/register`); mọi ảnh món ăn có `alt` mô tả, ảnh trang trí `alt=''`. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 31. NFR-A11Y-0031 — WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0031 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes/501] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá (Desktop Browser · Keyboard-Only Navigation): ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; mode='1280x800; pointer disabled; keyboard + axe-core'; Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá): Tỷ lệ tương phản chữ thường >= 4.5:1, chữ lớn/UI >= 3:1; các badge `Free`/`Members`/`Open`/`Closed`/`Winner` luôn kèm chữ hoặc biểu tượng; hiệu ứng chuyển động không cần thiết được triệt tiêu mà không làm ẩn nội dung. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 32. NFR-A11Y-0032 — WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0032 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/recipes/501] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/recipes/501` (Chi tiết Công thức, Cổng khóa 30% Preview, Video Player & Đánh giá): Tỷ lệ tương phản chữ thường >= 4.5:1, chữ lớn/UI >= 3:1; các badge `Free`/`Members`/`Open`/`Closed`/`Winner` luôn kèm chữ hoặc biểu tượng; hiệu ứng chuyển động không cần thiết được triệt tiêu mà không làm ẩn nội dung. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 33. NFR-A11Y-0033 — WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0033 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng (Desktop Browser · Keyboard-Only Navigation): ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; mode='1280x800; pointer disabled; keyboard + axe-core'; Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space` |
| 8 | **Kết quả mong đợi** | Trên `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng): Thứ tự focus đi đúng luồng thị giác; vòng sáng focus luôn nhìn thấy rõ trên cả nền sáng và nền tối Atelier; mọi thao tác chính thực hiện được mà không cần chuột. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 34. NFR-A11Y-0034 — WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0034 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7) [NFR-A11Y-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-02 Thứ tự Tab, Focus Ring rõ ràng & Không bẫy bàn phím (WCAG 2.1.1, 2.1.2, 2.4.3, 2.4.7). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Duyệt hết trang từ đầu đến cuối bằng `Tab`, `Shift+Tab`, `Enter`, `Space` |
| 8 | **Kết quả mong đợi** | Trên `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng): Thứ tự focus đi đúng luồng thị giác; vòng sáng focus luôn nhìn thấy rõ trên cả nền sáng và nền tối Atelier; mọi thao tác chính thực hiện được mà không cần chuột. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 35. NFR-A11Y-0035 — WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0035 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng (Desktop Browser · Keyboard-Only Navigation): ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; mode='1280x800; pointer disabled; keyboard + axe-core'; Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape` |
| 8 | **Kết quả mong đợi** | Trên `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng): Focus bị giữ chặt bên trong hộp thoại khi đang mở và tự động trả về đúng phần tử kích hoạt ban đầu ngay sau khi đóng bằng `Escape`. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 36. NFR-A11Y-0036 — WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0036 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2) [NFR-A11Y-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-07 Focus Trap trong Hộp thoại Modal, Đóng bằng `Escape` & Khôi phục Focus về nút mở (`useDialogAccessibility` — WCAG 2.4.3, 4.1.2). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Mở modal/dropdown trên trang -> nhấn `Tab`/`Shift+Tab` qua biên đầu/cuối -> nhấn `Escape` |
| 8 | **Kết quả mong đợi** | Trên `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng): Focus bị giữ chặt bên trong hộp thoại khi đang mở và tự động trả về đúng phần tử kích hoạt ban đầu ngay sau khi đóng bằng `Escape`. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 37. NFR-A11Y-0037 — WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0037 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng (Desktop Browser · Keyboard-Only Navigation): ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; mode='1280x800; pointer disabled; keyboard + axe-core'; Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng): 100% ô nhập có Accessible Name hợp lệ; thông báo lỗi đọc tự động qua `role='alert'` hoặc `aria-describedby` (như `#confirm-hint` trên `/register`); mọi ảnh món ăn có `alt` mô tả, ảnh trang trí `alt=''`. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 38. NFR-A11Y-0038 — WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0038 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3) [NFR-A11Y-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-03 & ACC-04 Nhãn Form (`<label htmlFor>`), Liên kết Lỗi (`aria-describedby` / `role='alert'`), Live Regions (`role='status'`) & `alt` Hình ảnh (WCAG 1.1.1, 1.3.1, 3.3.1, 4.1.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Submit form thiếu trường bắt buộc và quét Accessibility Tree + `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng): 100% ô nhập có Accessible Name hợp lệ; thông báo lỗi đọc tự động qua `role='alert'` hoặc `aria-describedby` (như `#confirm-hint` trên `/register`); mọi ảnh món ăn có `alt` mô tả, ảnh trang trí `alt=''`. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 39. NFR-A11Y-0039 — WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0039 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/contests] (Desktop Browser · Keyboard-Only Navigation) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng (Desktop Browser · Keyboard-Only Navigation): ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng) trong cấu hình '1280x800; pointer disabled; keyboard + axe-core'.<br>2. Thực hiện thao tác: Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; mode='1280x800; pointer disabled; keyboard + axe-core'; Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng): Tỷ lệ tương phản chữ thường >= 4.5:1, chữ lớn/UI >= 3:1; các badge `Free`/`Members`/`Open`/`Closed`/`Winner` luôn kèm chữ hoặc biểu tượng; hiệu ứng chuyển động không cần thiết được triệt tiêu mà không làm ẩn nội dung. Ở chế độ Desktop 1280x800 tắt chuột: toàn bộ luồng vận hành mượt 100% bằng bàn phím (Tab/Shift+Tab/Enter/Space/Escape) với vòng focus rõ nét. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |

### 40. NFR-A11Y-0040 — WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | NFR-A11Y-0040 |
| 3 | **Tên kiểm thử** | WCAG 2.1 AA [/contests] (Mobile Assistive Mode · Touch & Screen-Reader Tree) — ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3) [NFR-A11Y-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm toán nghiệm thu khả năng tiếp cận phi chức năng trên Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng (Mobile Assistive Mode · Touch & Screen-Reader Tree): ACC-01, ACC-05 & Reduced Motion: Tương phản màu >= 4.5:1, Không chỉ dùng màu sắc để báo trạng thái & Tôn trọng `prefers-reduced-motion: reduce` (WCAG 1.4.1, 1.4.3, 2.3.3). |
| 5 | **Môi trường kiểm thử** | Playwright + `@axe-core/playwright` + Accessibility Tree Inspector trên Chromium/Firefox/WebKit; chế độ điều hướng 100% bàn phím (không dùng chuột) và giả lập đọc màn hình mobile/desktop kèm `prefers-reduced-motion: reduce`. |
| 6 | **Các bước thực hiện** | 1. Mở `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng) trong cấu hình '360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'.<br>2. Thực hiện thao tác: Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core`.<br>3. Trích xuất Accessibility Tree, báo cáo `axe-core` và đối chiếu chuẩn WCAG 2.1 AA. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; mode='360x800; mobile accessibility tree & VoiceOver/TalkBack semantics'; Bật `prefers-reduced-motion: reduce` và chạy kiểm toán tương phản màu `axe-core` |
| 8 | **Kết quả mong đợi** | Trên `/contests` (Đấu trường Cuộc thi, Modal Nộp bài, Modal Bình chọn & Bảng Xếp hạng): Tỷ lệ tương phản chữ thường >= 4.5:1, chữ lớn/UI >= 3:1; các badge `Free`/`Members`/`Open`/`Closed`/`Winner` luôn kèm chữ hoặc biểu tượng; hiệu ứng chuyển động không cần thiết được triệt tiêu mà không làm ẩn nội dung. Ở chế độ Mobile 360x800 đọc màn hình: cây Accessibility công bố đúng role/name/state theo thứ tự đọc tự nhiên, vùng chạm đạt chuẩn và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: srsdetails/files/05-srs-ui-ux.md (ACC-01..07); srsdetails/files/02-srs-non-functional.md (NFR-ACC-01); AGENTS.md §6. |
