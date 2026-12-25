# UI-A11Y — Responsive (`360/768/1280px`), bàn phím, Focus Trap (`useDialogAccessibility`), Reduced Motion & WCAG 2.1 AA

- **Service / Ứng dụng:** `11-frontend` — React 18 + Vite SPA (`frontend/src/`)
- **Phạm vi trang & thành phần:** Toàn bộ 10 route trọng yếu + 5 modal chính sử dụng `useDialogAccessibility`, `luxury-tokens.css`, 4 trạng thái Loading/Empty/Error/Success
- **Mã nguồn đối chiếu:** `frontend/src/hooks/useDialogAccessibility.js`, `frontend/src/styles/luxury-tokens.css`, `frontend/src/styles/custom.css`
- **Fixture chuẩn:** Viewport 360x800, 768x1024, 1280x800, zoom 200%, `prefers-reduced-motion: reduce`, Tab/Shift+Tab focus trap, Escape đóng modal trả focus về trigger, kiểm toán axe-core.
- **Tổng số test case:** **200** (`Critical`: 75 · `Major`: 95 · `Minor`: 30)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `UI-A11Y-0001` | A11y [/] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0001] | Major | Untested |
| 2 | `UI-A11Y-0002` | A11y [/] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0002] | Minor | Untested |
| 3 | `UI-A11Y-0003` | A11y [/] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0003] | Minor | Untested |
| 4 | `UI-A11Y-0004` | A11y [/] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0004] | Major | Untested |
| 5 | `UI-A11Y-0005` | A11y [/] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0005] | Critical | Untested |
| 6 | `UI-A11Y-0006` | A11y [/] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0006] | Critical | Untested |
| 7 | `UI-A11Y-0007` | A11y [/] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0007] | Major | Untested |
| 8 | `UI-A11Y-0008` | A11y [/] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0008] | Major | Untested |
| 9 | `UI-A11Y-0009` | A11y [/] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0009] | Critical | Untested |
| 10 | `UI-A11Y-0010` | A11y [/] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0010] | Major | Untested |
| 11 | `UI-A11Y-0011` | A11y [/] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0011] | Major | Untested |
| 12 | `UI-A11Y-0012` | A11y [/] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0012] | Major | Untested |
| 13 | `UI-A11Y-0013` | A11y [/] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0013] | Major | Untested |
| 14 | `UI-A11Y-0014` | A11y [/] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0014] | Critical | Untested |
| 15 | `UI-A11Y-0015` | A11y [/] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0015] | Critical | Untested |
| 16 | `UI-A11Y-0016` | A11y [/login] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0016] | Major | Untested |
| 17 | `UI-A11Y-0017` | A11y [/login] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0017] | Minor | Untested |
| 18 | `UI-A11Y-0018` | A11y [/login] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0018] | Minor | Untested |
| 19 | `UI-A11Y-0019` | A11y [/login] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0019] | Major | Untested |
| 20 | `UI-A11Y-0020` | A11y [/login] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0020] | Critical | Untested |
| 21 | `UI-A11Y-0021` | A11y [/login] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0021] | Critical | Untested |
| 22 | `UI-A11Y-0022` | A11y [/login] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0022] | Major | Untested |
| 23 | `UI-A11Y-0023` | A11y [/login] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0023] | Major | Untested |
| 24 | `UI-A11Y-0024` | A11y [/login] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0024] | Critical | Untested |
| 25 | `UI-A11Y-0025` | A11y [/login] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0025] | Major | Untested |
| 26 | `UI-A11Y-0026` | A11y [/login] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0026] | Major | Untested |
| 27 | `UI-A11Y-0027` | A11y [/login] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0027] | Major | Untested |
| 28 | `UI-A11Y-0028` | A11y [/login] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0028] | Major | Untested |
| 29 | `UI-A11Y-0029` | A11y [/login] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0029] | Critical | Untested |
| 30 | `UI-A11Y-0030` | A11y [/login] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0030] | Critical | Untested |
| 31 | `UI-A11Y-0031` | A11y [/register] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0031] | Major | Untested |
| 32 | `UI-A11Y-0032` | A11y [/register] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0032] | Minor | Untested |
| 33 | `UI-A11Y-0033` | A11y [/register] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0033] | Minor | Untested |
| 34 | `UI-A11Y-0034` | A11y [/register] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0034] | Major | Untested |
| 35 | `UI-A11Y-0035` | A11y [/register] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0035] | Critical | Untested |
| 36 | `UI-A11Y-0036` | A11y [/register] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0036] | Critical | Untested |
| 37 | `UI-A11Y-0037` | A11y [/register] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0037] | Major | Untested |
| 38 | `UI-A11Y-0038` | A11y [/register] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0038] | Major | Untested |
| 39 | `UI-A11Y-0039` | A11y [/register] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0039] | Critical | Untested |
| 40 | `UI-A11Y-0040` | A11y [/register] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0040] | Major | Untested |
| 41 | `UI-A11Y-0041` | A11y [/register] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0041] | Major | Untested |
| 42 | `UI-A11Y-0042` | A11y [/register] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0042] | Major | Untested |
| 43 | `UI-A11Y-0043` | A11y [/register] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0043] | Major | Untested |
| 44 | `UI-A11Y-0044` | A11y [/register] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0044] | Critical | Untested |
| 45 | `UI-A11Y-0045` | A11y [/register] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0045] | Critical | Untested |
| 46 | `UI-A11Y-0046` | A11y [/recipes] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0046] | Major | Untested |
| 47 | `UI-A11Y-0047` | A11y [/recipes] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0047] | Minor | Untested |
| 48 | `UI-A11Y-0048` | A11y [/recipes] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0048] | Minor | Untested |
| 49 | `UI-A11Y-0049` | A11y [/recipes] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0049] | Major | Untested |
| 50 | `UI-A11Y-0050` | A11y [/recipes] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0050] | Critical | Untested |
| 51 | `UI-A11Y-0051` | A11y [/recipes] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0051] | Critical | Untested |
| 52 | `UI-A11Y-0052` | A11y [/recipes] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0052] | Major | Untested |
| 53 | `UI-A11Y-0053` | A11y [/recipes] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0053] | Major | Untested |
| 54 | `UI-A11Y-0054` | A11y [/recipes] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0054] | Critical | Untested |
| 55 | `UI-A11Y-0055` | A11y [/recipes] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0055] | Major | Untested |
| 56 | `UI-A11Y-0056` | A11y [/recipes] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0056] | Major | Untested |
| 57 | `UI-A11Y-0057` | A11y [/recipes] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0057] | Major | Untested |
| 58 | `UI-A11Y-0058` | A11y [/recipes] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0058] | Major | Untested |
| 59 | `UI-A11Y-0059` | A11y [/recipes] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0059] | Critical | Untested |
| 60 | `UI-A11Y-0060` | A11y [/recipes] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0060] | Critical | Untested |
| 61 | `UI-A11Y-0061` | A11y [/recipes/501] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0061] | Major | Untested |
| 62 | `UI-A11Y-0062` | A11y [/recipes/501] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0062] | Minor | Untested |
| 63 | `UI-A11Y-0063` | A11y [/recipes/501] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0063] | Minor | Untested |
| 64 | `UI-A11Y-0064` | A11y [/recipes/501] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0064] | Major | Untested |
| 65 | `UI-A11Y-0065` | A11y [/recipes/501] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0065] | Critical | Untested |
| 66 | `UI-A11Y-0066` | A11y [/recipes/501] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0066] | Critical | Untested |
| 67 | `UI-A11Y-0067` | A11y [/recipes/501] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0067] | Major | Untested |
| 68 | `UI-A11Y-0068` | A11y [/recipes/501] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0068] | Major | Untested |
| 69 | `UI-A11Y-0069` | A11y [/recipes/501] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0069] | Critical | Untested |
| 70 | `UI-A11Y-0070` | A11y [/recipes/501] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0070] | Major | Untested |
| 71 | `UI-A11Y-0071` | A11y [/recipes/501] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0071] | Major | Untested |
| 72 | `UI-A11Y-0072` | A11y [/recipes/501] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0072] | Major | Untested |
| 73 | `UI-A11Y-0073` | A11y [/recipes/501] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0073] | Major | Untested |
| 74 | `UI-A11Y-0074` | A11y [/recipes/501] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0074] | Critical | Untested |
| 75 | `UI-A11Y-0075` | A11y [/recipes/501] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0075] | Critical | Untested |
| 76 | `UI-A11Y-0076` | A11y [/tips] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0076] | Major | Untested |
| 77 | `UI-A11Y-0077` | A11y [/tips] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0077] | Minor | Untested |
| 78 | `UI-A11Y-0078` | A11y [/tips] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0078] | Minor | Untested |
| 79 | `UI-A11Y-0079` | A11y [/tips] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0079] | Major | Untested |
| 80 | `UI-A11Y-0080` | A11y [/tips] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0080] | Critical | Untested |
| 81 | `UI-A11Y-0081` | A11y [/tips] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0081] | Critical | Untested |
| 82 | `UI-A11Y-0082` | A11y [/tips] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0082] | Major | Untested |
| 83 | `UI-A11Y-0083` | A11y [/tips] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0083] | Major | Untested |
| 84 | `UI-A11Y-0084` | A11y [/tips] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0084] | Critical | Untested |
| 85 | `UI-A11Y-0085` | A11y [/tips] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0085] | Major | Untested |
| 86 | `UI-A11Y-0086` | A11y [/tips] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0086] | Major | Untested |
| 87 | `UI-A11Y-0087` | A11y [/tips] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0087] | Major | Untested |
| 88 | `UI-A11Y-0088` | A11y [/tips] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0088] | Major | Untested |
| 89 | `UI-A11Y-0089` | A11y [/tips] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0089] | Critical | Untested |
| 90 | `UI-A11Y-0090` | A11y [/tips] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0090] | Critical | Untested |
| 91 | `UI-A11Y-0091` | A11y [/contests] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0091] | Major | Untested |
| 92 | `UI-A11Y-0092` | A11y [/contests] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0092] | Minor | Untested |
| 93 | `UI-A11Y-0093` | A11y [/contests] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0093] | Minor | Untested |
| 94 | `UI-A11Y-0094` | A11y [/contests] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0094] | Major | Untested |
| 95 | `UI-A11Y-0095` | A11y [/contests] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0095] | Critical | Untested |
| 96 | `UI-A11Y-0096` | A11y [/contests] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0096] | Critical | Untested |
| 97 | `UI-A11Y-0097` | A11y [/contests] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0097] | Major | Untested |
| 98 | `UI-A11Y-0098` | A11y [/contests] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0098] | Major | Untested |
| 99 | `UI-A11Y-0099` | A11y [/contests] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0099] | Critical | Untested |
| 100 | `UI-A11Y-0100` | A11y [/contests] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0100] | Major | Untested |
| 101 | `UI-A11Y-0101` | A11y [/contests] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0101] | Major | Untested |
| 102 | `UI-A11Y-0102` | A11y [/contests] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0102] | Major | Untested |
| 103 | `UI-A11Y-0103` | A11y [/contests] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0103] | Major | Untested |
| 104 | `UI-A11Y-0104` | A11y [/contests] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0104] | Critical | Untested |
| 105 | `UI-A11Y-0105` | A11y [/contests] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0105] | Critical | Untested |
| 106 | `UI-A11Y-0106` | A11y [/announcements] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0106] | Major | Untested |
| 107 | `UI-A11Y-0107` | A11y [/announcements] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0107] | Minor | Untested |
| 108 | `UI-A11Y-0108` | A11y [/announcements] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0108] | Minor | Untested |
| 109 | `UI-A11Y-0109` | A11y [/announcements] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0109] | Major | Untested |
| 110 | `UI-A11Y-0110` | A11y [/announcements] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0110] | Critical | Untested |
| 111 | `UI-A11Y-0111` | A11y [/announcements] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0111] | Critical | Untested |
| 112 | `UI-A11Y-0112` | A11y [/announcements] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0112] | Major | Untested |
| 113 | `UI-A11Y-0113` | A11y [/announcements] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0113] | Major | Untested |
| 114 | `UI-A11Y-0114` | A11y [/announcements] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0114] | Critical | Untested |
| 115 | `UI-A11Y-0115` | A11y [/announcements] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0115] | Major | Untested |
| 116 | `UI-A11Y-0116` | A11y [/announcements] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0116] | Major | Untested |
| 117 | `UI-A11Y-0117` | A11y [/announcements] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0117] | Major | Untested |
| 118 | `UI-A11Y-0118` | A11y [/announcements] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0118] | Major | Untested |
| 119 | `UI-A11Y-0119` | A11y [/announcements] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0119] | Critical | Untested |
| 120 | `UI-A11Y-0120` | A11y [/announcements] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0120] | Critical | Untested |
| 121 | `UI-A11Y-0121` | A11y [/feedback] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0121] | Major | Untested |
| 122 | `UI-A11Y-0122` | A11y [/feedback] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0122] | Minor | Untested |
| 123 | `UI-A11Y-0123` | A11y [/feedback] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0123] | Minor | Untested |
| 124 | `UI-A11Y-0124` | A11y [/feedback] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0124] | Major | Untested |
| 125 | `UI-A11Y-0125` | A11y [/feedback] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0125] | Critical | Untested |
| 126 | `UI-A11Y-0126` | A11y [/feedback] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0126] | Critical | Untested |
| 127 | `UI-A11Y-0127` | A11y [/feedback] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0127] | Major | Untested |
| 128 | `UI-A11Y-0128` | A11y [/feedback] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0128] | Major | Untested |
| 129 | `UI-A11Y-0129` | A11y [/feedback] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0129] | Critical | Untested |
| 130 | `UI-A11Y-0130` | A11y [/feedback] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0130] | Major | Untested |
| 131 | `UI-A11Y-0131` | A11y [/feedback] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0131] | Major | Untested |
| 132 | `UI-A11Y-0132` | A11y [/feedback] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0132] | Major | Untested |
| 133 | `UI-A11Y-0133` | A11y [/feedback] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0133] | Major | Untested |
| 134 | `UI-A11Y-0134` | A11y [/feedback] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0134] | Critical | Untested |
| 135 | `UI-A11Y-0135` | A11y [/feedback] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0135] | Critical | Untested |
| 136 | `UI-A11Y-0136` | A11y [/admin] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0136] | Major | Untested |
| 137 | `UI-A11Y-0137` | A11y [/admin] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0137] | Minor | Untested |
| 138 | `UI-A11Y-0138` | A11y [/admin] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0138] | Minor | Untested |
| 139 | `UI-A11Y-0139` | A11y [/admin] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0139] | Major | Untested |
| 140 | `UI-A11Y-0140` | A11y [/admin] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0140] | Critical | Untested |
| 141 | `UI-A11Y-0141` | A11y [/admin] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0141] | Critical | Untested |
| 142 | `UI-A11Y-0142` | A11y [/admin] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0142] | Major | Untested |
| 143 | `UI-A11Y-0143` | A11y [/admin] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0143] | Major | Untested |
| 144 | `UI-A11Y-0144` | A11y [/admin] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0144] | Critical | Untested |
| 145 | `UI-A11Y-0145` | A11y [/admin] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0145] | Major | Untested |
| 146 | `UI-A11Y-0146` | A11y [/admin] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0146] | Major | Untested |
| 147 | `UI-A11Y-0147` | A11y [/admin] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0147] | Major | Untested |
| 148 | `UI-A11Y-0148` | A11y [/admin] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0148] | Major | Untested |
| 149 | `UI-A11Y-0149` | A11y [/admin] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0149] | Critical | Untested |
| 150 | `UI-A11Y-0150` | A11y [/admin] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0150] | Critical | Untested |
| 151 | `UI-A11Y-0151` | Dialog A11y [ContestSubmitModal (/contests)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0151] | Critical | Untested |
| 152 | `UI-A11Y-0152` | Dialog A11y [ContestSubmitModal (/contests)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0152] | Minor | Untested |
| 153 | `UI-A11Y-0153` | Dialog A11y [ContestSubmitModal (/contests)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0153] | Critical | Untested |
| 154 | `UI-A11Y-0154` | Dialog A11y [ContestSubmitModal (/contests)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0154] | Critical | Untested |
| 155 | `UI-A11Y-0155` | Dialog A11y [ContestSubmitModal (/contests)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0155] | Major | Untested |
| 156 | `UI-A11Y-0156` | Dialog A11y [ContestSubmitModal (/contests)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0156] | Critical | Untested |
| 157 | `UI-A11Y-0157` | Dialog A11y [ContestSubmitModal (/contests)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0157] | Critical | Untested |
| 158 | `UI-A11Y-0158` | Dialog A11y [ContestSubmitModal (/contests)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0158] | Minor | Untested |
| 159 | `UI-A11Y-0159` | Dialog A11y [ContestSubmitModal (/contests)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0159] | Major | Untested |
| 160 | `UI-A11Y-0160` | Dialog A11y [ContestSubmitModal (/contests)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0160] | Major | Untested |
| 161 | `UI-A11Y-0161` | Dialog A11y [ContestVotingModal (/contests)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0161] | Critical | Untested |
| 162 | `UI-A11Y-0162` | Dialog A11y [ContestVotingModal (/contests)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0162] | Minor | Untested |
| 163 | `UI-A11Y-0163` | Dialog A11y [ContestVotingModal (/contests)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0163] | Critical | Untested |
| 164 | `UI-A11Y-0164` | Dialog A11y [ContestVotingModal (/contests)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0164] | Critical | Untested |
| 165 | `UI-A11Y-0165` | Dialog A11y [ContestVotingModal (/contests)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0165] | Major | Untested |
| 166 | `UI-A11Y-0166` | Dialog A11y [ContestVotingModal (/contests)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0166] | Critical | Untested |
| 167 | `UI-A11Y-0167` | Dialog A11y [ContestVotingModal (/contests)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0167] | Critical | Untested |
| 168 | `UI-A11Y-0168` | Dialog A11y [ContestVotingModal (/contests)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0168] | Minor | Untested |
| 169 | `UI-A11Y-0169` | Dialog A11y [ContestVotingModal (/contests)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0169] | Major | Untested |
| 170 | `UI-A11Y-0170` | Dialog A11y [ContestVotingModal (/contests)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0170] | Major | Untested |
| 171 | `UI-A11Y-0171` | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0171] | Critical | Untested |
| 172 | `UI-A11Y-0172` | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0172] | Minor | Untested |
| 173 | `UI-A11Y-0173` | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0173] | Critical | Untested |
| 174 | `UI-A11Y-0174` | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0174] | Critical | Untested |
| 175 | `UI-A11Y-0175` | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0175] | Major | Untested |
| 176 | `UI-A11Y-0176` | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0176] | Critical | Untested |
| 177 | `UI-A11Y-0177` | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0177] | Critical | Untested |
| 178 | `UI-A11Y-0178` | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0178] | Minor | Untested |
| 179 | `UI-A11Y-0179` | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0179] | Major | Untested |
| 180 | `UI-A11Y-0180` | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0180] | Major | Untested |
| 181 | `UI-A11Y-0181` | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0181] | Critical | Untested |
| 182 | `UI-A11Y-0182` | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0182] | Minor | Untested |
| 183 | `UI-A11Y-0183` | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0183] | Critical | Untested |
| 184 | `UI-A11Y-0184` | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0184] | Critical | Untested |
| 185 | `UI-A11Y-0185` | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0185] | Major | Untested |
| 186 | `UI-A11Y-0186` | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0186] | Critical | Untested |
| 187 | `UI-A11Y-0187` | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0187] | Critical | Untested |
| 188 | `UI-A11Y-0188` | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0188] | Minor | Untested |
| 189 | `UI-A11Y-0189` | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0189] | Major | Untested |
| 190 | `UI-A11Y-0190` | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0190] | Major | Untested |
| 191 | `UI-A11Y-0191` | Dialog A11y [AnnouncementCitationModal (/announcements)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0191] | Critical | Untested |
| 192 | `UI-A11Y-0192` | Dialog A11y [AnnouncementCitationModal (/announcements)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0192] | Minor | Untested |
| 193 | `UI-A11Y-0193` | Dialog A11y [AnnouncementCitationModal (/announcements)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0193] | Critical | Untested |
| 194 | `UI-A11Y-0194` | Dialog A11y [AnnouncementCitationModal (/announcements)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0194] | Critical | Untested |
| 195 | `UI-A11Y-0195` | Dialog A11y [AnnouncementCitationModal (/announcements)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0195] | Major | Untested |
| 196 | `UI-A11Y-0196` | Dialog A11y [AnnouncementCitationModal (/announcements)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0196] | Critical | Untested |
| 197 | `UI-A11Y-0197` | Dialog A11y [AnnouncementCitationModal (/announcements)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0197] | Critical | Untested |
| 198 | `UI-A11Y-0198` | Dialog A11y [AnnouncementCitationModal (/announcements)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0198] | Minor | Untested |
| 199 | `UI-A11Y-0199` | Dialog A11y [AnnouncementCitationModal (/announcements)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0199] | Major | Untested |
| 200 | `UI-A11Y-0200` | Dialog A11y [AnnouncementCitationModal (/announcements)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0200] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. UI-A11Y-0001 — A11y [/] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0001 |
| 3 | **Tên kiểm thử** | A11y [/] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình viewport=360x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Trên Trang chủ HomePage (/), 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf xếp cột gọn trong 360px, Navbar mobile và nút chính đều bấm được không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 2. UI-A11Y-0002 — A11y [/] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0002 |
| 3 | **Tên kiểm thử** | A11y [/] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình viewport=768x1024.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Trên Trang chủ HomePage (/), 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf phân bổ lưới trung gian cân đối ở 768x1024, không đè chữ hay che nút. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 3. UI-A11Y-0003 — A11y [/] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0003 |
| 3 | **Tên kiểm thử** | A11y [/] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình viewport=1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Trên Trang chủ HomePage (/), 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf căn lề chuẩn thiết kế 1280px với phân cấp tiêu đề H1->H2->H3 mạch lạc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 4. UI-A11Y-0004 — A11y [/] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0004 |
| 3 | **Tên kiểm thử** | A11y [/] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình browser zoom=200% tại 1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; browser zoom=200% tại 1280x800 |
| 8 | **Kết quả mong đợi** | Khi phóng to 200% trên /, văn bản và 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf tự xuống dòng, không bị overflow:hidden cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 5. UI-A11Y-0005 — A11y [/] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0005 |
| 3 | **Tên kiểm thử** | A11y [/] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình Keyboard Tab / Shift+Tab.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; Keyboard Tab / Shift+Tab |
| 8 | **Kết quả mong đợi** | Khi duyệt bàn phím qua 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf trên /, thứ tự focus đi đúng luồng đọc tự nhiên, focus ring luôn rõ và không kẹt focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 6. UI-A11Y-0006 — A11y [/] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0006 |
| 3 | **Tên kiểm thử** | A11y [/] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình Keyboard Enter / Space.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; Keyboard Enter / Space |
| 8 | **Kết quả mong đợi** | Trên /, các điều khiển trong 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf dùng đúng <button>/<a> (không dùng div onClick trần) nên kích hoạt chính xác bằng Enter/Space. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 7. UI-A11Y-0007 — A11y [/] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0007 |
| 3 | **Tên kiểm thử** | A11y [/] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình Inspect Accessibility Tree.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; Inspect Accessibility Tree |
| 8 | **Kết quả mong đợi** | Accessibility Tree của Trang chủ HomePage (/) có đủ landmark điều hướng/nội dung chính và thẻ H1 định danh đúng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 8. UI-A11Y-0008 — A11y [/] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0008 |
| 3 | **Tên kiểm thử** | A11y [/] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình Inspect toàn bộ <img>/<svg> trên DOM.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; Inspect toàn bộ <img>/<svg> trên DOM |
| 8 | **Kết quả mong đợi** | Trên /, mọi hình ảnh thuộc 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf đều khai báo alt hợp lệ; icon trang trí có aria-hidden='true' hoặc alt=''. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 9. UI-A11Y-0009 — A11y [/] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0009 |
| 3 | **Tên kiểm thử** | A11y [/] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình Inspect form controls & live error alerts.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; Inspect form controls & live error alerts |
| 8 | **Kết quả mong đợi** | Các trường tương tác thuộc 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf trên / có accessible name rõ ràng (và ghi nhận đúng defect nếu thiếu htmlFor như FeedbackPage). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 10. UI-A11Y-0010 — A11y [/] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0010 |
| 3 | **Tên kiểm thử** | A11y [/] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình Audit axe-core color-contrast.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; Audit axe-core color-contrast |
| 8 | **Kết quả mong đợi** | Trên /, màu chữ và viền điều khiển của 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf trên nền sáng/tối luxury-tokens.css đều đạt ngưỡng tương phản WCAG AA. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 11. UI-A11Y-0011 — A11y [/] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0011 |
| 3 | **Tên kiểm thử** | A11y [/] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình Emulate prefers-reduced-motion: reduce.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; Emulate prefers-reduced-motion: reduce |
| 8 | **Kết quả mong đợi** | Khi bật reduced-motion trên /, toàn bộ 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf hiển thị đầy đủ tức thì, không phụ thuộc hiệu ứng cuộn hay animation kéo dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 12. UI-A11Y-0012 — A11y [/] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0012 |
| 3 | **Tên kiểm thử** | A11y [/] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình Giả lập API đang tải (pending 1000ms).<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; Giả lập API đang tải (pending 1000ms) |
| 8 | **Kết quả mong đợi** | Khi dữ liệu của / đang tải, giao diện hiển thị chỉ báo role='status'/skeleton giữ khung cho 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf, tránh nhảy bố cục CLS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 13. UI-A11Y-0013 — A11y [/] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0013 |
| 3 | **Tên kiểm thử** | A11y [/] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình Giả lập dữ liệu rỗng / không khớp bộ lọc.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; Giả lập dữ liệu rỗng / không khớp bộ lọc |
| 8 | **Kết quả mong đợi** | Trên /, trạng thái rỗng/không khớp bộ lọc tại 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf có lời dẫn dễ hiểu kèm nút xóa lọc/tạo mới/chuyển hướng phù hợp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 14. UI-A11Y-0014 — A11y [/] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0014 |
| 3 | **Tên kiểm thử** | A11y [/] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình Giả lập lỗi API 500 hoặc lỗi submit.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; Giả lập lỗi API 500 hoặc lỗi submit |
| 8 | **Kết quả mong đợi** | Khi xảy ra lỗi trên /, thông báo hiển thị trong vùng role='alert' tại 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf không lộ stack trace và cho phép thao tác thử lại bằng bàn phím. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 15. UI-A11Y-0015 — A11y [/] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0015 |
| 3 | **Tên kiểm thử** | A11y [/] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang chủ HomePage (/): Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở / (Trang chủ HomePage) với cấu hình axe.run() full page check.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf.<br>3. Thực thi bài kiểm tra 'Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/'; surface='Trang chủ HomePage'; axe.run() full page check |
| 8 | **Kết quả mong đợi** | Kết quả quét axe-core trên Trang chủ HomePage (/) xác nhận cấu trúc ARIA của 7 section (HomeHero..Academy), CTA chính và kệ RecipeShelf hợp lệ, mọi phát hiện đều được phân loại minh bạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 16. UI-A11Y-0016 — A11y [/login] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0016 |
| 3 | **Tên kiểm thử** | A11y [/login] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình viewport=360x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Trên Trang đăng nhập LoginPage (/login), form #login-email, #login-password, nút Show password và nút Sign In xếp cột gọn trong 360px, Navbar mobile và nút chính đều bấm được không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 17. UI-A11Y-0017 — A11y [/login] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0017 |
| 3 | **Tên kiểm thử** | A11y [/login] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình viewport=768x1024.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Trên Trang đăng nhập LoginPage (/login), form #login-email, #login-password, nút Show password và nút Sign In phân bổ lưới trung gian cân đối ở 768x1024, không đè chữ hay che nút. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 18. UI-A11Y-0018 — A11y [/login] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0018 |
| 3 | **Tên kiểm thử** | A11y [/login] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình viewport=1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Trên Trang đăng nhập LoginPage (/login), form #login-email, #login-password, nút Show password và nút Sign In căn lề chuẩn thiết kế 1280px với phân cấp tiêu đề H1->H2->H3 mạch lạc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 19. UI-A11Y-0019 — A11y [/login] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0019 |
| 3 | **Tên kiểm thử** | A11y [/login] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình browser zoom=200% tại 1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; browser zoom=200% tại 1280x800 |
| 8 | **Kết quả mong đợi** | Khi phóng to 200% trên /login, văn bản và form #login-email, #login-password, nút Show password và nút Sign In tự xuống dòng, không bị overflow:hidden cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 20. UI-A11Y-0020 — A11y [/login] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0020 |
| 3 | **Tên kiểm thử** | A11y [/login] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình Keyboard Tab / Shift+Tab.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; Keyboard Tab / Shift+Tab |
| 8 | **Kết quả mong đợi** | Khi duyệt bàn phím qua form #login-email, #login-password, nút Show password và nút Sign In trên /login, thứ tự focus đi đúng luồng đọc tự nhiên, focus ring luôn rõ và không kẹt focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 21. UI-A11Y-0021 — A11y [/login] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0021 |
| 3 | **Tên kiểm thử** | A11y [/login] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình Keyboard Enter / Space.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; Keyboard Enter / Space |
| 8 | **Kết quả mong đợi** | Trên /login, các điều khiển trong form #login-email, #login-password, nút Show password và nút Sign In dùng đúng <button>/<a> (không dùng div onClick trần) nên kích hoạt chính xác bằng Enter/Space. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 22. UI-A11Y-0022 — A11y [/login] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0022 |
| 3 | **Tên kiểm thử** | A11y [/login] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình Inspect Accessibility Tree.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; Inspect Accessibility Tree |
| 8 | **Kết quả mong đợi** | Accessibility Tree của Trang đăng nhập LoginPage (/login) có đủ landmark điều hướng/nội dung chính và thẻ H1 định danh đúng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 23. UI-A11Y-0023 — A11y [/login] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0023 |
| 3 | **Tên kiểm thử** | A11y [/login] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình Inspect toàn bộ <img>/<svg> trên DOM.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; Inspect toàn bộ <img>/<svg> trên DOM |
| 8 | **Kết quả mong đợi** | Trên /login, mọi hình ảnh thuộc form #login-email, #login-password, nút Show password và nút Sign In đều khai báo alt hợp lệ; icon trang trí có aria-hidden='true' hoặc alt=''. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 24. UI-A11Y-0024 — A11y [/login] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0024 |
| 3 | **Tên kiểm thử** | A11y [/login] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình Inspect form controls & live error alerts.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; Inspect form controls & live error alerts |
| 8 | **Kết quả mong đợi** | Các trường tương tác thuộc form #login-email, #login-password, nút Show password và nút Sign In trên /login có accessible name rõ ràng (và ghi nhận đúng defect nếu thiếu htmlFor như FeedbackPage). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 25. UI-A11Y-0025 — A11y [/login] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0025 |
| 3 | **Tên kiểm thử** | A11y [/login] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình Audit axe-core color-contrast.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; Audit axe-core color-contrast |
| 8 | **Kết quả mong đợi** | Trên /login, màu chữ và viền điều khiển của form #login-email, #login-password, nút Show password và nút Sign In trên nền sáng/tối luxury-tokens.css đều đạt ngưỡng tương phản WCAG AA. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 26. UI-A11Y-0026 — A11y [/login] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0026 |
| 3 | **Tên kiểm thử** | A11y [/login] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình Emulate prefers-reduced-motion: reduce.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; Emulate prefers-reduced-motion: reduce |
| 8 | **Kết quả mong đợi** | Khi bật reduced-motion trên /login, toàn bộ form #login-email, #login-password, nút Show password và nút Sign In hiển thị đầy đủ tức thì, không phụ thuộc hiệu ứng cuộn hay animation kéo dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 27. UI-A11Y-0027 — A11y [/login] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0027 |
| 3 | **Tên kiểm thử** | A11y [/login] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình Giả lập API đang tải (pending 1000ms).<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; Giả lập API đang tải (pending 1000ms) |
| 8 | **Kết quả mong đợi** | Khi dữ liệu của /login đang tải, giao diện hiển thị chỉ báo role='status'/skeleton giữ khung cho form #login-email, #login-password, nút Show password và nút Sign In, tránh nhảy bố cục CLS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 28. UI-A11Y-0028 — A11y [/login] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0028 |
| 3 | **Tên kiểm thử** | A11y [/login] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình Giả lập dữ liệu rỗng / không khớp bộ lọc.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; Giả lập dữ liệu rỗng / không khớp bộ lọc |
| 8 | **Kết quả mong đợi** | Trên /login, trạng thái rỗng/không khớp bộ lọc tại form #login-email, #login-password, nút Show password và nút Sign In có lời dẫn dễ hiểu kèm nút xóa lọc/tạo mới/chuyển hướng phù hợp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 29. UI-A11Y-0029 — A11y [/login] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0029 |
| 3 | **Tên kiểm thử** | A11y [/login] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình Giả lập lỗi API 500 hoặc lỗi submit.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; Giả lập lỗi API 500 hoặc lỗi submit |
| 8 | **Kết quả mong đợi** | Khi xảy ra lỗi trên /login, thông báo hiển thị trong vùng role='alert' tại form #login-email, #login-password, nút Show password và nút Sign In không lộ stack trace và cho phép thao tác thử lại bằng bàn phím. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 30. UI-A11Y-0030 — A11y [/login] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0030 |
| 3 | **Tên kiểm thử** | A11y [/login] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng nhập LoginPage (/login): Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /login (Trang đăng nhập LoginPage) với cấu hình axe.run() full page check.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form #login-email, #login-password, nút Show password và nút Sign In.<br>3. Thực thi bài kiểm tra 'Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/login'; surface='Trang đăng nhập LoginPage'; axe.run() full page check |
| 8 | **Kết quả mong đợi** | Kết quả quét axe-core trên Trang đăng nhập LoginPage (/login) xác nhận cấu trúc ARIA của form #login-email, #login-password, nút Show password và nút Sign In hợp lệ, mọi phát hiện đều được phân loại minh bạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 31. UI-A11Y-0031 — A11y [/register] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0031 |
| 3 | **Tên kiểm thử** | A11y [/register] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình viewport=360x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Trên Trang đăng ký RegisterPage (/register), 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay xếp cột gọn trong 360px, Navbar mobile và nút chính đều bấm được không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 32. UI-A11Y-0032 — A11y [/register] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0032 |
| 3 | **Tên kiểm thử** | A11y [/register] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình viewport=768x1024.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Trên Trang đăng ký RegisterPage (/register), 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay phân bổ lưới trung gian cân đối ở 768x1024, không đè chữ hay che nút. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 33. UI-A11Y-0033 — A11y [/register] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0033 |
| 3 | **Tên kiểm thử** | A11y [/register] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình viewport=1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Trên Trang đăng ký RegisterPage (/register), 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay căn lề chuẩn thiết kế 1280px với phân cấp tiêu đề H1->H2->H3 mạch lạc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 34. UI-A11Y-0034 — A11y [/register] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0034 |
| 3 | **Tên kiểm thử** | A11y [/register] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình browser zoom=200% tại 1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; browser zoom=200% tại 1280x800 |
| 8 | **Kết quả mong đợi** | Khi phóng to 200% trên /register, văn bản và 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay tự xuống dòng, không bị overflow:hidden cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 35. UI-A11Y-0035 — A11y [/register] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0035 |
| 3 | **Tên kiểm thử** | A11y [/register] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình Keyboard Tab / Shift+Tab.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; Keyboard Tab / Shift+Tab |
| 8 | **Kết quả mong đợi** | Khi duyệt bàn phím qua 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay trên /register, thứ tự focus đi đúng luồng đọc tự nhiên, focus ring luôn rõ và không kẹt focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 36. UI-A11Y-0036 — A11y [/register] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0036 |
| 3 | **Tên kiểm thử** | A11y [/register] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình Keyboard Enter / Space.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; Keyboard Enter / Space |
| 8 | **Kết quả mong đợi** | Trên /register, các điều khiển trong 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay dùng đúng <button>/<a> (không dùng div onClick trần) nên kích hoạt chính xác bằng Enter/Space. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 37. UI-A11Y-0037 — A11y [/register] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0037 |
| 3 | **Tên kiểm thử** | A11y [/register] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình Inspect Accessibility Tree.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; Inspect Accessibility Tree |
| 8 | **Kết quả mong đợi** | Accessibility Tree của Trang đăng ký RegisterPage (/register) có đủ landmark điều hướng/nội dung chính và thẻ H1 định danh đúng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 38. UI-A11Y-0038 — A11y [/register] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0038 |
| 3 | **Tên kiểm thử** | A11y [/register] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình Inspect toàn bộ <img>/<svg> trên DOM.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; Inspect toàn bộ <img>/<svg> trên DOM |
| 8 | **Kết quả mong đợi** | Trên /register, mọi hình ảnh thuộc 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay đều khai báo alt hợp lệ; icon trang trí có aria-hidden='true' hoặc alt=''. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 39. UI-A11Y-0039 — A11y [/register] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0039 |
| 3 | **Tên kiểm thử** | A11y [/register] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình Inspect form controls & live error alerts.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; Inspect form controls & live error alerts |
| 8 | **Kết quả mong đợi** | Các trường tương tác thuộc 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay trên /register có accessible name rõ ràng (và ghi nhận đúng defect nếu thiếu htmlFor như FeedbackPage). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 40. UI-A11Y-0040 — A11y [/register] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0040 |
| 3 | **Tên kiểm thử** | A11y [/register] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình Audit axe-core color-contrast.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; Audit axe-core color-contrast |
| 8 | **Kết quả mong đợi** | Trên /register, màu chữ và viền điều khiển của 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay trên nền sáng/tối luxury-tokens.css đều đạt ngưỡng tương phản WCAG AA. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 41. UI-A11Y-0041 — A11y [/register] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0041 |
| 3 | **Tên kiểm thử** | A11y [/register] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình Emulate prefers-reduced-motion: reduce.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; Emulate prefers-reduced-motion: reduce |
| 8 | **Kết quả mong đợi** | Khi bật reduced-motion trên /register, toàn bộ 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay hiển thị đầy đủ tức thì, không phụ thuộc hiệu ứng cuộn hay animation kéo dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 42. UI-A11Y-0042 — A11y [/register] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0042 |
| 3 | **Tên kiểm thử** | A11y [/register] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình Giả lập API đang tải (pending 1000ms).<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; Giả lập API đang tải (pending 1000ms) |
| 8 | **Kết quả mong đợi** | Khi dữ liệu của /register đang tải, giao diện hiển thị chỉ báo role='status'/skeleton giữ khung cho 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay, tránh nhảy bố cục CLS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 43. UI-A11Y-0043 — A11y [/register] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0043 |
| 3 | **Tên kiểm thử** | A11y [/register] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình Giả lập dữ liệu rỗng / không khớp bộ lọc.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; Giả lập dữ liệu rỗng / không khớp bộ lọc |
| 8 | **Kết quả mong đợi** | Trên /register, trạng thái rỗng/không khớp bộ lọc tại 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay có lời dẫn dễ hiểu kèm nút xóa lọc/tạo mới/chuyển hướng phù hợp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 44. UI-A11Y-0044 — A11y [/register] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0044 |
| 3 | **Tên kiểm thử** | A11y [/register] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình Giả lập lỗi API 500 hoặc lỗi submit.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; Giả lập lỗi API 500 hoặc lỗi submit |
| 8 | **Kết quả mong đợi** | Khi xảy ra lỗi trên /register, thông báo hiển thị trong vùng role='alert' tại 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay không lộ stack trace và cho phép thao tác thử lại bằng bàn phím. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 45. UI-A11Y-0045 — A11y [/register] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0045 |
| 3 | **Tên kiểm thử** | A11y [/register] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang đăng ký RegisterPage (/register): Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /register (Trang đăng ký RegisterPage) với cấu hình axe.run() full page check.<br>2. Kiểm tra trực tiếp trên cụm thành phần: 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay.<br>3. Thực thi bài kiểm tra 'Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/register'; surface='Trang đăng ký RegisterPage'; axe.run() full page check |
| 8 | **Kết quả mong đợi** | Kết quả quét axe-core trên Trang đăng ký RegisterPage (/register) xác nhận cấu trúc ARIA của 10 input đăng ký/thanh toán, 2 nút chọn gói aria-pressed và nút Pay hợp lệ, mọi phát hiện đều được phân loại minh bạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 46. UI-A11Y-0046 — A11y [/recipes] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0046 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình viewport=360x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Trên Thư viện công thức RecipesPage (/recipes), ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard xếp cột gọn trong 360px, Navbar mobile và nút chính đều bấm được không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 47. UI-A11Y-0047 — A11y [/recipes] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0047 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình viewport=768x1024.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Trên Thư viện công thức RecipesPage (/recipes), ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard phân bổ lưới trung gian cân đối ở 768x1024, không đè chữ hay che nút. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 48. UI-A11Y-0048 — A11y [/recipes] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0048 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình viewport=1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Trên Thư viện công thức RecipesPage (/recipes), ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard căn lề chuẩn thiết kế 1280px với phân cấp tiêu đề H1->H2->H3 mạch lạc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 49. UI-A11Y-0049 — A11y [/recipes] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0049 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình browser zoom=200% tại 1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; browser zoom=200% tại 1280x800 |
| 8 | **Kết quả mong đợi** | Khi phóng to 200% trên /recipes, văn bản và ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard tự xuống dòng, không bị overflow:hidden cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 50. UI-A11Y-0050 — A11y [/recipes] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0050 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình Keyboard Tab / Shift+Tab.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; Keyboard Tab / Shift+Tab |
| 8 | **Kết quả mong đợi** | Khi duyệt bàn phím qua ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard trên /recipes, thứ tự focus đi đúng luồng đọc tự nhiên, focus ring luôn rõ và không kẹt focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 51. UI-A11Y-0051 — A11y [/recipes] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0051 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình Keyboard Enter / Space.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; Keyboard Enter / Space |
| 8 | **Kết quả mong đợi** | Trên /recipes, các điều khiển trong ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard dùng đúng <button>/<a> (không dùng div onClick trần) nên kích hoạt chính xác bằng Enter/Space. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 52. UI-A11Y-0052 — A11y [/recipes] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0052 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình Inspect Accessibility Tree.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; Inspect Accessibility Tree |
| 8 | **Kết quả mong đợi** | Accessibility Tree của Thư viện công thức RecipesPage (/recipes) có đủ landmark điều hướng/nội dung chính và thẻ H1 định danh đúng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 53. UI-A11Y-0053 — A11y [/recipes] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0053 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình Inspect toàn bộ <img>/<svg> trên DOM.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; Inspect toàn bộ <img>/<svg> trên DOM |
| 8 | **Kết quả mong đợi** | Trên /recipes, mọi hình ảnh thuộc ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard đều khai báo alt hợp lệ; icon trang trí có aria-hidden='true' hoặc alt=''. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 54. UI-A11Y-0054 — A11y [/recipes] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0054 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình Inspect form controls & live error alerts.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; Inspect form controls & live error alerts |
| 8 | **Kết quả mong đợi** | Các trường tương tác thuộc ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard trên /recipes có accessible name rõ ràng (và ghi nhận đúng defect nếu thiếu htmlFor như FeedbackPage). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 55. UI-A11Y-0055 — A11y [/recipes] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0055 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình Audit axe-core color-contrast.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; Audit axe-core color-contrast |
| 8 | **Kết quả mong đợi** | Trên /recipes, màu chữ và viền điều khiển của ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard trên nền sáng/tối luxury-tokens.css đều đạt ngưỡng tương phản WCAG AA. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 56. UI-A11Y-0056 — A11y [/recipes] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0056 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình Emulate prefers-reduced-motion: reduce.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; Emulate prefers-reduced-motion: reduce |
| 8 | **Kết quả mong đợi** | Khi bật reduced-motion trên /recipes, toàn bộ ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard hiển thị đầy đủ tức thì, không phụ thuộc hiệu ứng cuộn hay animation kéo dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 57. UI-A11Y-0057 — A11y [/recipes] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0057 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình Giả lập API đang tải (pending 1000ms).<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; Giả lập API đang tải (pending 1000ms) |
| 8 | **Kết quả mong đợi** | Khi dữ liệu của /recipes đang tải, giao diện hiển thị chỉ báo role='status'/skeleton giữ khung cho ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard, tránh nhảy bố cục CLS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 58. UI-A11Y-0058 — A11y [/recipes] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0058 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình Giả lập dữ liệu rỗng / không khớp bộ lọc.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; Giả lập dữ liệu rỗng / không khớp bộ lọc |
| 8 | **Kết quả mong đợi** | Trên /recipes, trạng thái rỗng/không khớp bộ lọc tại ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard có lời dẫn dễ hiểu kèm nút xóa lọc/tạo mới/chuyển hướng phù hợp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 59. UI-A11Y-0059 — A11y [/recipes] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0059 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình Giả lập lỗi API 500 hoặc lỗi submit.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; Giả lập lỗi API 500 hoặc lỗi submit |
| 8 | **Kết quả mong đợi** | Khi xảy ra lỗi trên /recipes, thông báo hiển thị trong vùng role='alert' tại ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard không lộ stack trace và cho phép thao tác thử lại bằng bàn phím. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 60. UI-A11Y-0060 — A11y [/recipes] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0060 |
| 3 | **Tên kiểm thử** | A11y [/recipes] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Thư viện công thức RecipesPage (/recipes): Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes (Thư viện công thức RecipesPage) với cấu hình axe.run() full page check.<br>2. Kiểm tra trực tiếp trên cụm thành phần: ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard.<br>3. Thực thi bài kiểm tra 'Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes'; surface='Thư viện công thức RecipesPage'; axe.run() full page check |
| 8 | **Kết quả mong đợi** | Kết quả quét axe-core trên Thư viện công thức RecipesPage (/recipes) xác nhận cấu trúc ARIA của ô tìm kiếm debounce, chip danh mục/định dạng và lưới RecipeCard hợp lệ, mọi phát hiện đều được phân loại minh bạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 61. UI-A11Y-0061 — A11y [/recipes/501] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0061 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình viewport=360x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Trên Chi tiết công thức RecipeDetailPage (/recipes/501), tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét xếp cột gọn trong 360px, Navbar mobile và nút chính đều bấm được không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 62. UI-A11Y-0062 — A11y [/recipes/501] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0062 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình viewport=768x1024.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Trên Chi tiết công thức RecipeDetailPage (/recipes/501), tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét phân bổ lưới trung gian cân đối ở 768x1024, không đè chữ hay che nút. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 63. UI-A11Y-0063 — A11y [/recipes/501] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0063 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình viewport=1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Trên Chi tiết công thức RecipeDetailPage (/recipes/501), tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét căn lề chuẩn thiết kế 1280px với phân cấp tiêu đề H1->H2->H3 mạch lạc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 64. UI-A11Y-0064 — A11y [/recipes/501] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0064 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình browser zoom=200% tại 1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; browser zoom=200% tại 1280x800 |
| 8 | **Kết quả mong đợi** | Khi phóng to 200% trên /recipes/501, văn bản và tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét tự xuống dòng, không bị overflow:hidden cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 65. UI-A11Y-0065 — A11y [/recipes/501] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0065 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình Keyboard Tab / Shift+Tab.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; Keyboard Tab / Shift+Tab |
| 8 | **Kết quả mong đợi** | Khi duyệt bàn phím qua tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét trên /recipes/501, thứ tự focus đi đúng luồng đọc tự nhiên, focus ring luôn rõ và không kẹt focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 66. UI-A11Y-0066 — A11y [/recipes/501] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0066 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình Keyboard Enter / Space.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; Keyboard Enter / Space |
| 8 | **Kết quả mong đợi** | Trên /recipes/501, các điều khiển trong tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét dùng đúng <button>/<a> (không dùng div onClick trần) nên kích hoạt chính xác bằng Enter/Space. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 67. UI-A11Y-0067 — A11y [/recipes/501] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0067 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình Inspect Accessibility Tree.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; Inspect Accessibility Tree |
| 8 | **Kết quả mong đợi** | Accessibility Tree của Chi tiết công thức RecipeDetailPage (/recipes/501) có đủ landmark điều hướng/nội dung chính và thẻ H1 định danh đúng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 68. UI-A11Y-0068 — A11y [/recipes/501] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0068 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình Inspect toàn bộ <img>/<svg> trên DOM.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; Inspect toàn bộ <img>/<svg> trên DOM |
| 8 | **Kết quả mong đợi** | Trên /recipes/501, mọi hình ảnh thuộc tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét đều khai báo alt hợp lệ; icon trang trí có aria-hidden='true' hoặc alt=''. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 69. UI-A11Y-0069 — A11y [/recipes/501] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0069 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình Inspect form controls & live error alerts.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; Inspect form controls & live error alerts |
| 8 | **Kết quả mong đợi** | Các trường tương tác thuộc tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét trên /recipes/501 có accessible name rõ ràng (và ghi nhận đúng defect nếu thiếu htmlFor như FeedbackPage). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 70. UI-A11Y-0070 — A11y [/recipes/501] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0070 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình Audit axe-core color-contrast.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; Audit axe-core color-contrast |
| 8 | **Kết quả mong đợi** | Trên /recipes/501, màu chữ và viền điều khiển của tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét trên nền sáng/tối luxury-tokens.css đều đạt ngưỡng tương phản WCAG AA. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 71. UI-A11Y-0071 — A11y [/recipes/501] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0071 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình Emulate prefers-reduced-motion: reduce.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; Emulate prefers-reduced-motion: reduce |
| 8 | **Kết quả mong đợi** | Khi bật reduced-motion trên /recipes/501, toàn bộ tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét hiển thị đầy đủ tức thì, không phụ thuộc hiệu ứng cuộn hay animation kéo dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 72. UI-A11Y-0072 — A11y [/recipes/501] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0072 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình Giả lập API đang tải (pending 1000ms).<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; Giả lập API đang tải (pending 1000ms) |
| 8 | **Kết quả mong đợi** | Khi dữ liệu của /recipes/501 đang tải, giao diện hiển thị chỉ báo role='status'/skeleton giữ khung cho tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét, tránh nhảy bố cục CLS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 73. UI-A11Y-0073 — A11y [/recipes/501] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0073 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình Giả lập dữ liệu rỗng / không khớp bộ lọc.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; Giả lập dữ liệu rỗng / không khớp bộ lọc |
| 8 | **Kết quả mong đợi** | Trên /recipes/501, trạng thái rỗng/không khớp bộ lọc tại tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét có lời dẫn dễ hiểu kèm nút xóa lọc/tạo mới/chuyển hướng phù hợp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 74. UI-A11Y-0074 — A11y [/recipes/501] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0074 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình Giả lập lỗi API 500 hoặc lỗi submit.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; Giả lập lỗi API 500 hoặc lỗi submit |
| 8 | **Kết quả mong đợi** | Khi xảy ra lỗi trên /recipes/501, thông báo hiển thị trong vùng role='alert' tại tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét không lộ stack trace và cho phép thao tác thử lại bằng bàn phím. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 75. UI-A11Y-0075 — A11y [/recipes/501] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0075 |
| 3 | **Tên kiểm thử** | A11y [/recipes/501] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Chi tiết công thức RecipeDetailPage (/recipes/501): Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/501 (Chi tiết công thức RecipeDetailPage) với cấu hình axe.run() full page check.<br>2. Kiểm tra trực tiếp trên cụm thành phần: tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét.<br>3. Thực thi bài kiểm tra 'Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/501'; surface='Chi tiết công thức RecipeDetailPage'; axe.run() full page check |
| 8 | **Kết quả mong đợi** | Kết quả quét axe-core trên Chi tiết công thức RecipeDetailPage (/recipes/501) xác nhận cấu trúc ARIA của tiêu đề món ăn, danh sách nguyên liệu, trình phát video/PreviewGateCard và form nhận xét hợp lệ, mọi phát hiện đều được phân loại minh bạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 76. UI-A11Y-0076 — A11y [/tips] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0076 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình viewport=360x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Trên Trang mẹo nấu ăn Tips (/tips), bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo xếp cột gọn trong 360px, Navbar mobile và nút chính đều bấm được không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 77. UI-A11Y-0077 — A11y [/tips] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0077 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình viewport=768x1024.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Trên Trang mẹo nấu ăn Tips (/tips), bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo phân bổ lưới trung gian cân đối ở 768x1024, không đè chữ hay che nút. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 78. UI-A11Y-0078 — A11y [/tips] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0078 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình viewport=1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Trên Trang mẹo nấu ăn Tips (/tips), bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo căn lề chuẩn thiết kế 1280px với phân cấp tiêu đề H1->H2->H3 mạch lạc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 79. UI-A11Y-0079 — A11y [/tips] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0079 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình browser zoom=200% tại 1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; browser zoom=200% tại 1280x800 |
| 8 | **Kết quả mong đợi** | Khi phóng to 200% trên /tips, văn bản và bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo tự xuống dòng, không bị overflow:hidden cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 80. UI-A11Y-0080 — A11y [/tips] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0080 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình Keyboard Tab / Shift+Tab.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; Keyboard Tab / Shift+Tab |
| 8 | **Kết quả mong đợi** | Khi duyệt bàn phím qua bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo trên /tips, thứ tự focus đi đúng luồng đọc tự nhiên, focus ring luôn rõ và không kẹt focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 81. UI-A11Y-0081 — A11y [/tips] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0081 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình Keyboard Enter / Space.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; Keyboard Enter / Space |
| 8 | **Kết quả mong đợi** | Trên /tips, các điều khiển trong bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo dùng đúng <button>/<a> (không dùng div onClick trần) nên kích hoạt chính xác bằng Enter/Space. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 82. UI-A11Y-0082 — A11y [/tips] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0082 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình Inspect Accessibility Tree.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; Inspect Accessibility Tree |
| 8 | **Kết quả mong đợi** | Accessibility Tree của Trang mẹo nấu ăn Tips (/tips) có đủ landmark điều hướng/nội dung chính và thẻ H1 định danh đúng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 83. UI-A11Y-0083 — A11y [/tips] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0083 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình Inspect toàn bộ <img>/<svg> trên DOM.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; Inspect toàn bộ <img>/<svg> trên DOM |
| 8 | **Kết quả mong đợi** | Trên /tips, mọi hình ảnh thuộc bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo đều khai báo alt hợp lệ; icon trang trí có aria-hidden='true' hoặc alt=''. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 84. UI-A11Y-0084 — A11y [/tips] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0084 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình Inspect form controls & live error alerts.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; Inspect form controls & live error alerts |
| 8 | **Kết quả mong đợi** | Các trường tương tác thuộc bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo trên /tips có accessible name rõ ràng (và ghi nhận đúng defect nếu thiếu htmlFor như FeedbackPage). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 85. UI-A11Y-0085 — A11y [/tips] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0085 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình Audit axe-core color-contrast.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; Audit axe-core color-contrast |
| 8 | **Kết quả mong đợi** | Trên /tips, màu chữ và viền điều khiển của bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo trên nền sáng/tối luxury-tokens.css đều đạt ngưỡng tương phản WCAG AA. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 86. UI-A11Y-0086 — A11y [/tips] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0086 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình Emulate prefers-reduced-motion: reduce.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; Emulate prefers-reduced-motion: reduce |
| 8 | **Kết quả mong đợi** | Khi bật reduced-motion trên /tips, toàn bộ bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo hiển thị đầy đủ tức thì, không phụ thuộc hiệu ứng cuộn hay animation kéo dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 87. UI-A11Y-0087 — A11y [/tips] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0087 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình Giả lập API đang tải (pending 1000ms).<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; Giả lập API đang tải (pending 1000ms) |
| 8 | **Kết quả mong đợi** | Khi dữ liệu của /tips đang tải, giao diện hiển thị chỉ báo role='status'/skeleton giữ khung cho bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo, tránh nhảy bố cục CLS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 88. UI-A11Y-0088 — A11y [/tips] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0088 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình Giả lập dữ liệu rỗng / không khớp bộ lọc.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; Giả lập dữ liệu rỗng / không khớp bộ lọc |
| 8 | **Kết quả mong đợi** | Trên /tips, trạng thái rỗng/không khớp bộ lọc tại bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo có lời dẫn dễ hiểu kèm nút xóa lọc/tạo mới/chuyển hướng phù hợp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 89. UI-A11Y-0089 — A11y [/tips] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0089 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình Giả lập lỗi API 500 hoặc lỗi submit.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; Giả lập lỗi API 500 hoặc lỗi submit |
| 8 | **Kết quả mong đợi** | Khi xảy ra lỗi trên /tips, thông báo hiển thị trong vùng role='alert' tại bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo không lộ stack trace và cho phép thao tác thử lại bằng bàn phím. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 90. UI-A11Y-0090 — A11y [/tips] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0090 |
| 3 | **Tên kiểm thử** | A11y [/tips] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang mẹo nấu ăn Tips (/tips): Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /tips (Trang mẹo nấu ăn Tips) với cấu hình axe.run() full page check.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo.<br>3. Thực thi bài kiểm tra 'Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; surface='Trang mẹo nấu ăn Tips'; axe.run() full page check |
| 8 | **Kết quả mong đợi** | Kết quả quét axe-core trên Trang mẹo nấu ăn Tips (/tips) xác nhận cấu trúc ARIA của bộ lọc AtelierDropdown, lưới thẻ mẹo, thanh phân trang và modal đọc mẹo hợp lệ, mọi phát hiện đều được phân loại minh bạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 91. UI-A11Y-0091 — A11y [/contests] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0091 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình viewport=360x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Trên Trang cuộc thi ContestsPage (/contests), bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi xếp cột gọn trong 360px, Navbar mobile và nút chính đều bấm được không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 92. UI-A11Y-0092 — A11y [/contests] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0092 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình viewport=768x1024.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Trên Trang cuộc thi ContestsPage (/contests), bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi phân bổ lưới trung gian cân đối ở 768x1024, không đè chữ hay che nút. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 93. UI-A11Y-0093 — A11y [/contests] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0093 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình viewport=1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Trên Trang cuộc thi ContestsPage (/contests), bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi căn lề chuẩn thiết kế 1280px với phân cấp tiêu đề H1->H2->H3 mạch lạc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 94. UI-A11Y-0094 — A11y [/contests] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0094 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình browser zoom=200% tại 1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; browser zoom=200% tại 1280x800 |
| 8 | **Kết quả mong đợi** | Khi phóng to 200% trên /contests, văn bản và bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi tự xuống dòng, không bị overflow:hidden cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 95. UI-A11Y-0095 — A11y [/contests] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0095 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình Keyboard Tab / Shift+Tab.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; Keyboard Tab / Shift+Tab |
| 8 | **Kết quả mong đợi** | Khi duyệt bàn phím qua bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi trên /contests, thứ tự focus đi đúng luồng đọc tự nhiên, focus ring luôn rõ và không kẹt focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 96. UI-A11Y-0096 — A11y [/contests] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0096 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình Keyboard Enter / Space.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; Keyboard Enter / Space |
| 8 | **Kết quả mong đợi** | Trên /contests, các điều khiển trong bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi dùng đúng <button>/<a> (không dùng div onClick trần) nên kích hoạt chính xác bằng Enter/Space. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 97. UI-A11Y-0097 — A11y [/contests] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0097 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình Inspect Accessibility Tree.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; Inspect Accessibility Tree |
| 8 | **Kết quả mong đợi** | Accessibility Tree của Trang cuộc thi ContestsPage (/contests) có đủ landmark điều hướng/nội dung chính và thẻ H1 định danh đúng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 98. UI-A11Y-0098 — A11y [/contests] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0098 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình Inspect toàn bộ <img>/<svg> trên DOM.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; Inspect toàn bộ <img>/<svg> trên DOM |
| 8 | **Kết quả mong đợi** | Trên /contests, mọi hình ảnh thuộc bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi đều khai báo alt hợp lệ; icon trang trí có aria-hidden='true' hoặc alt=''. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 99. UI-A11Y-0099 — A11y [/contests] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0099 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình Inspect form controls & live error alerts.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; Inspect form controls & live error alerts |
| 8 | **Kết quả mong đợi** | Các trường tương tác thuộc bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi trên /contests có accessible name rõ ràng (và ghi nhận đúng defect nếu thiếu htmlFor như FeedbackPage). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 100. UI-A11Y-0100 — A11y [/contests] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0100 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình Audit axe-core color-contrast.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; Audit axe-core color-contrast |
| 8 | **Kết quả mong đợi** | Trên /contests, màu chữ và viền điều khiển của bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi trên nền sáng/tối luxury-tokens.css đều đạt ngưỡng tương phản WCAG AA. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 101. UI-A11Y-0101 — A11y [/contests] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0101 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình Emulate prefers-reduced-motion: reduce.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; Emulate prefers-reduced-motion: reduce |
| 8 | **Kết quả mong đợi** | Khi bật reduced-motion trên /contests, toàn bộ bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi hiển thị đầy đủ tức thì, không phụ thuộc hiệu ứng cuộn hay animation kéo dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 102. UI-A11Y-0102 — A11y [/contests] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0102 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình Giả lập API đang tải (pending 1000ms).<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; Giả lập API đang tải (pending 1000ms) |
| 8 | **Kết quả mong đợi** | Khi dữ liệu của /contests đang tải, giao diện hiển thị chỉ báo role='status'/skeleton giữ khung cho bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi, tránh nhảy bố cục CLS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 103. UI-A11Y-0103 — A11y [/contests] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0103 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình Giả lập dữ liệu rỗng / không khớp bộ lọc.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; Giả lập dữ liệu rỗng / không khớp bộ lọc |
| 8 | **Kết quả mong đợi** | Trên /contests, trạng thái rỗng/không khớp bộ lọc tại bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi có lời dẫn dễ hiểu kèm nút xóa lọc/tạo mới/chuyển hướng phù hợp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 104. UI-A11Y-0104 — A11y [/contests] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0104 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình Giả lập lỗi API 500 hoặc lỗi submit.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; Giả lập lỗi API 500 hoặc lỗi submit |
| 8 | **Kết quả mong đợi** | Khi xảy ra lỗi trên /contests, thông báo hiển thị trong vùng role='alert' tại bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi không lộ stack trace và cho phép thao tác thử lại bằng bàn phím. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 105. UI-A11Y-0105 — A11y [/contests] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0105 |
| 3 | **Tên kiểm thử** | A11y [/contests] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang cuộc thi ContestsPage (/contests): Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /contests (Trang cuộc thi ContestsPage) với cấu hình axe.run() full page check.<br>2. Kiểm tra trực tiếp trên cụm thành phần: bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi.<br>3. Thực thi bài kiểm tra 'Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/contests'; surface='Trang cuộc thi ContestsPage'; axe.run() full page check |
| 8 | **Kết quả mong đợi** | Kết quả quét axe-core trên Trang cuộc thi ContestsPage (/contests) xác nhận cấu trúc ARIA của bục vinh danh Hall of Fame, bộ lọc trạng thái/loại và danh sách thẻ cuộc thi hợp lệ, mọi phát hiện đều được phân loại minh bạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 106. UI-A11Y-0106 — A11y [/announcements] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0106 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình viewport=360x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Trên Trang thông báo AnnouncementsPage (/announcements), thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin xếp cột gọn trong 360px, Navbar mobile và nút chính đều bấm được không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 107. UI-A11Y-0107 — A11y [/announcements] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0107 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình viewport=768x1024.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Trên Trang thông báo AnnouncementsPage (/announcements), thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin phân bổ lưới trung gian cân đối ở 768x1024, không đè chữ hay che nút. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 108. UI-A11Y-0108 — A11y [/announcements] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0108 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình viewport=1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Trên Trang thông báo AnnouncementsPage (/announcements), thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin căn lề chuẩn thiết kế 1280px với phân cấp tiêu đề H1->H2->H3 mạch lạc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 109. UI-A11Y-0109 — A11y [/announcements] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0109 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình browser zoom=200% tại 1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; browser zoom=200% tại 1280x800 |
| 8 | **Kết quả mong đợi** | Khi phóng to 200% trên /announcements, văn bản và thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin tự xuống dòng, không bị overflow:hidden cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 110. UI-A11Y-0110 — A11y [/announcements] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0110 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình Keyboard Tab / Shift+Tab.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; Keyboard Tab / Shift+Tab |
| 8 | **Kết quả mong đợi** | Khi duyệt bàn phím qua thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin trên /announcements, thứ tự focus đi đúng luồng đọc tự nhiên, focus ring luôn rõ và không kẹt focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 111. UI-A11Y-0111 — A11y [/announcements] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0111 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình Keyboard Enter / Space.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; Keyboard Enter / Space |
| 8 | **Kết quả mong đợi** | Trên /announcements, các điều khiển trong thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin dùng đúng <button>/<a> (không dùng div onClick trần) nên kích hoạt chính xác bằng Enter/Space. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 112. UI-A11Y-0112 — A11y [/announcements] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0112 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình Inspect Accessibility Tree.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; Inspect Accessibility Tree |
| 8 | **Kết quả mong đợi** | Accessibility Tree của Trang thông báo AnnouncementsPage (/announcements) có đủ landmark điều hướng/nội dung chính và thẻ H1 định danh đúng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 113. UI-A11Y-0113 — A11y [/announcements] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0113 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình Inspect toàn bộ <img>/<svg> trên DOM.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; Inspect toàn bộ <img>/<svg> trên DOM |
| 8 | **Kết quả mong đợi** | Trên /announcements, mọi hình ảnh thuộc thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin đều khai báo alt hợp lệ; icon trang trí có aria-hidden='true' hoặc alt=''. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 114. UI-A11Y-0114 — A11y [/announcements] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0114 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình Inspect form controls & live error alerts.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; Inspect form controls & live error alerts |
| 8 | **Kết quả mong đợi** | Các trường tương tác thuộc thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin trên /announcements có accessible name rõ ràng (và ghi nhận đúng defect nếu thiếu htmlFor như FeedbackPage). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 115. UI-A11Y-0115 — A11y [/announcements] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0115 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình Audit axe-core color-contrast.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; Audit axe-core color-contrast |
| 8 | **Kết quả mong đợi** | Trên /announcements, màu chữ và viền điều khiển của thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin trên nền sáng/tối luxury-tokens.css đều đạt ngưỡng tương phản WCAG AA. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 116. UI-A11Y-0116 — A11y [/announcements] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0116 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình Emulate prefers-reduced-motion: reduce.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; Emulate prefers-reduced-motion: reduce |
| 8 | **Kết quả mong đợi** | Khi bật reduced-motion trên /announcements, toàn bộ thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin hiển thị đầy đủ tức thì, không phụ thuộc hiệu ứng cuộn hay animation kéo dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 117. UI-A11Y-0117 — A11y [/announcements] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0117 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình Giả lập API đang tải (pending 1000ms).<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; Giả lập API đang tải (pending 1000ms) |
| 8 | **Kết quả mong đợi** | Khi dữ liệu của /announcements đang tải, giao diện hiển thị chỉ báo role='status'/skeleton giữ khung cho thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin, tránh nhảy bố cục CLS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 118. UI-A11Y-0118 — A11y [/announcements] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0118 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình Giả lập dữ liệu rỗng / không khớp bộ lọc.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; Giả lập dữ liệu rỗng / không khớp bộ lọc |
| 8 | **Kết quả mong đợi** | Trên /announcements, trạng thái rỗng/không khớp bộ lọc tại thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin có lời dẫn dễ hiểu kèm nút xóa lọc/tạo mới/chuyển hướng phù hợp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 119. UI-A11Y-0119 — A11y [/announcements] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0119 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình Giả lập lỗi API 500 hoặc lỗi submit.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; Giả lập lỗi API 500 hoặc lỗi submit |
| 8 | **Kết quả mong đợi** | Khi xảy ra lỗi trên /announcements, thông báo hiển thị trong vùng role='alert' tại thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin không lộ stack trace và cho phép thao tác thử lại bằng bàn phím. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 120. UI-A11Y-0120 — A11y [/announcements] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0120 |
| 3 | **Tên kiểm thử** | A11y [/announcements] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang thông báo AnnouncementsPage (/announcements): Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /announcements (Trang thông báo AnnouncementsPage) với cấu hình axe.run() full page check.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin.<br>3. Thực thi bài kiểm tra 'Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/announcements'; surface='Trang thông báo AnnouncementsPage'; axe.run() full page check |
| 8 | **Kết quả mong đợi** | Kết quả quét axe-core trên Trang thông báo AnnouncementsPage (/announcements) xác nhận cấu trúc ARIA của thanh SpotlightBar, công tắc GRID/LIST, nút Applause và thẻ bản tin hợp lệ, mọi phát hiện đều được phân loại minh bạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 121. UI-A11Y-0121 — A11y [/feedback] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0121 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình viewport=360x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Trên Trang góp ý FeedbackPage (/feedback), form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor xếp cột gọn trong 360px, Navbar mobile và nút chính đều bấm được không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 122. UI-A11Y-0122 — A11y [/feedback] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0122 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình viewport=768x1024.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Trên Trang góp ý FeedbackPage (/feedback), form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor phân bổ lưới trung gian cân đối ở 768x1024, không đè chữ hay che nút. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 123. UI-A11Y-0123 — A11y [/feedback] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0123 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình viewport=1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Trên Trang góp ý FeedbackPage (/feedback), form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor căn lề chuẩn thiết kế 1280px với phân cấp tiêu đề H1->H2->H3 mạch lạc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 124. UI-A11Y-0124 — A11y [/feedback] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0124 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình browser zoom=200% tại 1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; browser zoom=200% tại 1280x800 |
| 8 | **Kết quả mong đợi** | Khi phóng to 200% trên /feedback, văn bản và form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor tự xuống dòng, không bị overflow:hidden cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 125. UI-A11Y-0125 — A11y [/feedback] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0125 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình Keyboard Tab / Shift+Tab.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; Keyboard Tab / Shift+Tab |
| 8 | **Kết quả mong đợi** | Khi duyệt bàn phím qua form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor trên /feedback, thứ tự focus đi đúng luồng đọc tự nhiên, focus ring luôn rõ và không kẹt focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 126. UI-A11Y-0126 — A11y [/feedback] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0126 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình Keyboard Enter / Space.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; Keyboard Enter / Space |
| 8 | **Kết quả mong đợi** | Trên /feedback, các điều khiển trong form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor dùng đúng <button>/<a> (không dùng div onClick trần) nên kích hoạt chính xác bằng Enter/Space. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 127. UI-A11Y-0127 — A11y [/feedback] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0127 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình Inspect Accessibility Tree.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; Inspect Accessibility Tree |
| 8 | **Kết quả mong đợi** | Accessibility Tree của Trang góp ý FeedbackPage (/feedback) có đủ landmark điều hướng/nội dung chính và thẻ H1 định danh đúng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 128. UI-A11Y-0128 — A11y [/feedback] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0128 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình Inspect toàn bộ <img>/<svg> trên DOM.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; Inspect toàn bộ <img>/<svg> trên DOM |
| 8 | **Kết quả mong đợi** | Trên /feedback, mọi hình ảnh thuộc form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor đều khai báo alt hợp lệ; icon trang trí có aria-hidden='true' hoặc alt=''. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 129. UI-A11Y-0129 — A11y [/feedback] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0129 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình Inspect form controls & live error alerts.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; Inspect form controls & live error alerts |
| 8 | **Kết quả mong đợi** | Các trường tương tác thuộc form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor trên /feedback có accessible name rõ ràng (và ghi nhận đúng defect nếu thiếu htmlFor như FeedbackPage). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 130. UI-A11Y-0130 — A11y [/feedback] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0130 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình Audit axe-core color-contrast.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; Audit axe-core color-contrast |
| 8 | **Kết quả mong đợi** | Trên /feedback, màu chữ và viền điều khiển của form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor trên nền sáng/tối luxury-tokens.css đều đạt ngưỡng tương phản WCAG AA. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 131. UI-A11Y-0131 — A11y [/feedback] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0131 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình Emulate prefers-reduced-motion: reduce.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; Emulate prefers-reduced-motion: reduce |
| 8 | **Kết quả mong đợi** | Khi bật reduced-motion trên /feedback, toàn bộ form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor hiển thị đầy đủ tức thì, không phụ thuộc hiệu ứng cuộn hay animation kéo dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 132. UI-A11Y-0132 — A11y [/feedback] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0132 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình Giả lập API đang tải (pending 1000ms).<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; Giả lập API đang tải (pending 1000ms) |
| 8 | **Kết quả mong đợi** | Khi dữ liệu của /feedback đang tải, giao diện hiển thị chỉ báo role='status'/skeleton giữ khung cho form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor, tránh nhảy bố cục CLS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 133. UI-A11Y-0133 — A11y [/feedback] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0133 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình Giả lập dữ liệu rỗng / không khớp bộ lọc.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; Giả lập dữ liệu rỗng / không khớp bộ lọc |
| 8 | **Kết quả mong đợi** | Trên /feedback, trạng thái rỗng/không khớp bộ lọc tại form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor có lời dẫn dễ hiểu kèm nút xóa lọc/tạo mới/chuyển hướng phù hợp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 134. UI-A11Y-0134 — A11y [/feedback] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0134 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình Giả lập lỗi API 500 hoặc lỗi submit.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; Giả lập lỗi API 500 hoặc lỗi submit |
| 8 | **Kết quả mong đợi** | Khi xảy ra lỗi trên /feedback, thông báo hiển thị trong vùng role='alert' tại form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor không lộ stack trace và cho phép thao tác thử lại bằng bàn phím. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 135. UI-A11Y-0135 — A11y [/feedback] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0135 |
| 3 | **Tên kiểm thử** | A11y [/feedback] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Trang góp ý FeedbackPage (/feedback): Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /feedback (Trang góp ý FeedbackPage) với cấu hình axe.run() full page check.<br>2. Kiểm tra trực tiếp trên cụm thành phần: form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor.<br>3. Thực thi bài kiểm tra 'Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/feedback'; surface='Trang góp ý FeedbackPage'; axe.run() full page check |
| 8 | **Kết quả mong đợi** | Kết quả quét axe-core trên Trang góp ý FeedbackPage (/feedback) xác nhận cấu trúc ARIA của form góp ý (Name/Email/Comments), banner thành viên và cảnh báo kiểm toán htmlFor hợp lệ, mọi phát hiện đều được phân loại minh bạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 136. UI-A11Y-0136 — A11y [/admin] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0136 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth) [UI-A11Y-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình viewport=360x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Responsive Mobile 360x800: không tràn ngang ngoài ý muốn (scrollWidth <= clientWidth)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Trên Bảng quản trị AdminDashboardPage (/admin), thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination xếp cột gọn trong 360px, Navbar mobile và nút chính đều bấm được không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 137. UI-A11Y-0137 — A11y [/admin] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0137 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp [UI-A11Y-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình viewport=768x1024.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Responsive Tablet 768x1024: lưới thẻ và thanh điều hướng tái sắp xếp không chồng lấp' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Trên Bảng quản trị AdminDashboardPage (/admin), thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination phân bổ lưới trung gian cân đối ở 768x1024, không đè chữ hay che nút. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 138. UI-A11Y-0138 — A11y [/admin] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0138 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier [UI-A11Y-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình viewport=1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Responsive Desktop 1280x800: chiều rộng nội dung, khoảng trắng và phân cấp tiêu đề chuẩn Atelier' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Trên Bảng quản trị AdminDashboardPage (/admin), thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination căn lề chuẩn thiết kế 1280px với phân cấp tiêu đề H1->H2->H3 mạch lạc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 139. UI-A11Y-0139 — A11y [/admin] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0139 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động [UI-A11Y-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình browser zoom=200% tại 1280x800.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Phóng to trình duyệt 200% (WCAG 1.4.4 Resize Text): không mất nội dung hay cắt nút hành động' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; browser zoom=200% tại 1280x800 |
| 8 | **Kết quả mong đợi** | Khi phóng to 200% trên /admin, văn bản và thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination tự xuống dòng, không bị overflow:hidden cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 140. UI-A11Y-0140 — A11y [/admin] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0140 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring [UI-A11Y-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình Keyboard Tab / Shift+Tab.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Điều hướng toàn trang bằng phím Tab / Shift+Tab: thứ tự focus tuyến tính và thấy rõ focus ring' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; Keyboard Tab / Shift+Tab |
| 8 | **Kết quả mong đợi** | Khi duyệt bàn phím qua thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination trên /admin, thứ tự focus đi đúng luồng đọc tự nhiên, focus ring luôn rõ và không kẹt focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 141. UI-A11Y-0141 — A11y [/admin] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0141 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa [UI-A11Y-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình Keyboard Enter / Space.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Kích hoạt mọi nút hành động và liên kết bằng phím Enter / Space đúng thẻ ngữ nghĩa' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; Keyboard Enter / Space |
| 8 | **Kết quả mong đợi** | Trên /admin, các điều khiển trong thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination dùng đúng <button>/<a> (không dùng div onClick trần) nên kích hoạt chính xác bằng Enter/Space. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 142. UI-A11Y-0142 — A11y [/admin] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0142 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng [UI-A11Y-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình Inspect Accessibility Tree.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Cấu trúc Landmark ngữ nghĩa (<header>, <nav>, <main>, <footer>) và tiêu đề chính <h1> rõ ràng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; Inspect Accessibility Tree |
| 8 | **Kết quả mong đợi** | Accessibility Tree của Bảng quản trị AdminDashboardPage (/admin) có đủ landmark điều hướng/nội dung chính và thẻ H1 định danh đúng trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 143. UI-A11Y-0143 — A11y [/admin] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0143 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí) [UI-A11Y-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình Inspect toàn bộ <img>/<svg> trên DOM.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Tất cả hình ảnh và minh họa có thuộc tính alt phù hợp (alt mô tả hoặc alt='' trang trí)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; Inspect toàn bộ <img>/<svg> trên DOM |
| 8 | **Kết quả mong đợi** | Trên /admin, mọi hình ảnh thuộc thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination đều khai báo alt hợp lệ; icon trang trí có aria-hidden='true' hoặc alt=''. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 144. UI-A11Y-0144 — A11y [/admin] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0144 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận [UI-A11Y-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình Inspect form controls & live error alerts.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Nhãn điều khiển biểu mẫu (<label htmlFor> / aria-label) và liên kết thông báo lỗi dễ tiếp cận' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; Inspect form controls & live error alerts |
| 8 | **Kết quả mong đợi** | Các trường tương tác thuộc thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination trên /admin có accessible name rõ ràng (và ghi nhận đúng defect nếu thiếu htmlFor như FeedbackPage). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 145. UI-A11Y-0145 — A11y [/admin] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0145 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI) [UI-A11Y-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình Audit axe-core color-contrast.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Độ tương phản màu chữ & nút bấm đạt chuẩn WCAG 2.1 AA (>= 4.5:1 chữ thường, >= 3:1 chữ lớn/UI)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; Audit axe-core color-contrast |
| 8 | **Kết quả mong đợi** | Trên /admin, màu chữ và viền điều khiển của thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination trên nền sáng/tối luxury-tokens.css đều đạt ngưỡng tương phản WCAG AA. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 146. UI-A11Y-0146 — A11y [/admin] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0146 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0 [UI-A11Y-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình Emulate prefers-reduced-motion: reduce.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Tôn trọng prefers-reduced-motion: reduce — giảm chuyển động nhưng không làm kẹt nội dung ở opacity:0' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; Emulate prefers-reduced-motion: reduce |
| 8 | **Kết quả mong đợi** | Khi bật reduced-motion trên /admin, toàn bộ thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination hiển thị đầy đủ tức thì, không phụ thuộc hiệu ứng cuộn hay animation kéo dài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 147. UI-A11Y-0147 — A11y [/admin] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0147 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định [UI-A11Y-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình Giả lập API đang tải (pending 1000ms).<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Trạng thái Loading công bố rõ qua role='status' / aria-busy hoặc skeleton giữ chỗ ổn định' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; Giả lập API đang tải (pending 1000ms) |
| 8 | **Kết quả mong đợi** | Khi dữ liệu của /admin đang tải, giao diện hiển thị chỉ báo role='status'/skeleton giữ khung cho thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination, tránh nhảy bố cục CLS. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 148. UI-A11Y-0148 — A11y [/admin] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0148 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA) [UI-A11Y-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình Giả lập dữ liệu rỗng / không khớp bộ lọc.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Trạng thái Empty hiển thị thông điệp giải thích rõ ràng kèm hành động tiếp theo (CTA)' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; Giả lập dữ liệu rỗng / không khớp bộ lọc |
| 8 | **Kết quả mong đợi** | Trên /admin, trạng thái rỗng/không khớp bộ lọc tại thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination có lời dẫn dễ hiểu kèm nút xóa lọc/tạo mới/chuyển hướng phù hợp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 149. UI-A11Y-0149 — A11y [/admin] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0149 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi [UI-A11Y-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình Giả lập lỗi API 500 hoặc lỗi submit.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Trạng thái Error công bố qua role='alert' thân thiện kèm cơ chế thử lại hoặc sửa lỗi' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; Giả lập lỗi API 500 hoặc lỗi submit |
| 8 | **Kết quả mong đợi** | Khi xảy ra lỗi trên /admin, thông báo hiển thị trong vùng role='alert' tại thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination không lộ stack trace và cho phép thao tác thử lại bằng bàn phím. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 150. UI-A11Y-0150 — A11y [/admin] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0150 |
| 3 | **Tên kiểm thử** | A11y [/admin] — Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng [UI-A11Y-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm toán Accessibility & Responsive trên Bảng quản trị AdminDashboardPage (/admin): Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở /admin (Bảng quản trị AdminDashboardPage) với cấu hình axe.run() full page check.<br>2. Kiểm tra trực tiếp trên cụm thành phần: thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination.<br>3. Thực thi bài kiểm tra 'Quét tự động axe-core trên DOM đã render không phát sinh vi phạm ARIA role/name/state nghiêm trọng' và đối chiếu DOM + Accessibility Tree. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; surface='Bảng quản trị AdminDashboardPage'; axe.run() full page check |
| 8 | **Kết quả mong đợi** | Kết quả quét axe-core trên Bảng quản trị AdminDashboardPage (/admin) xác nhận cấu trúc ARIA của thanh 8 tab AdminDashboardNav, thẻ KPI/doanh thu, bảng dữ liệu và AdminPagination hợp lệ, mọi phát hiện đều được phân loại minh bạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 151. UI-A11Y-0151 — Dialog A11y [ContestSubmitModal (/contests)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0151 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestSubmitModal (/contests)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nộp bài dự thi cuộc thi: Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestSubmitModal (/contests) thông qua nút 'Submit Entry' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog (isOpen: false -> true).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestSubmitModal (/contests)'; trigger='nút 'Submit Entry' trên thẻ cuộc thi'; isOpen: false -> true |
| 8 | **Kết quả mong đợi** | Ngay khi mở Modal nộp bài dự thi cuộc thi từ nút 'Submit Entry' trên thẻ cuộc thi, document.activeElement chuyển vào ô nhập tiêu đề / nút đóng modal bên trong dialog (useDialogAccessibility L21). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 152. UI-A11Y-0152 — Dialog A11y [ContestSubmitModal (/contests)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0152 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestSubmitModal (/contests)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nộp bài dự thi cuộc thi: Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestSubmitModal (/contests) thông qua nút 'Submit Entry' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog (Empty focusable list fallback).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestSubmitModal (/contests)'; trigger='nút 'Submit Entry' trên thẻ cuộc thi'; Empty focusable list fallback |
| 8 | **Kết quả mong đợi** | Trên ContestSubmitModal (/contests), nếu không có phần tử con focusable thì container dialog (tabIndex=-1) nhận focus an toàn, không văng lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 153. UI-A11Y-0153 — Dialog A11y [ContestSubmitModal (/contests)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0153 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestSubmitModal (/contests)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nộp bài dự thi cuộc thi: Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestSubmitModal (/contests) thông qua nút 'Submit Entry' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) (Active = lastElement -> press Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestSubmitModal (/contests)'; trigger='nút 'Submit Entry' trên thẻ cuộc thi'; Active = lastElement -> press Tab |
| 8 | **Kết quả mong đợi** | Trong Modal nộp bài dự thi cuộc thi, nhấn Tab ở nút cuối cùng gọi preventDefault() và đưa focus quay về ô nhập tiêu đề / nút đóng modal, không lọt ra trang nền. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 154. UI-A11Y-0154 — Dialog A11y [ContestSubmitModal (/contests)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0154 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestSubmitModal (/contests)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nộp bài dự thi cuộc thi: Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestSubmitModal (/contests) thông qua nút 'Submit Entry' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) (Active = firstElement -> press Shift+Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestSubmitModal (/contests)'; trigger='nút 'Submit Entry' trên thẻ cuộc thi'; Active = firstElement -> press Shift+Tab |
| 8 | **Kết quả mong đợi** | Trong Modal nộp bài dự thi cuộc thi, nhấn Shift+Tab tại ô nhập tiêu đề / nút đóng modal vòng focus ngược về điều khiển cuối cùng của modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 155. UI-A11Y-0155 — Dialog A11y [ContestSubmitModal (/contests)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0155 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestSubmitModal (/contests)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nộp bài dự thi cuộc thi: Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestSubmitModal (/contests) thông qua nút 'Submit Entry' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal (Programmatic external focus -> press Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestSubmitModal (/contests)'; trigger='nút 'Submit Entry' trên thẻ cuộc thi'; Programmatic external focus -> press Tab |
| 8 | **Kết quả mong đợi** | Khi ContestSubmitModal (/contests) đang mở mà focus lệch ra ngoài, phím Tab lập tức kéo focus trở lại ô nhập tiêu đề / nút đóng modal bên trong modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 156. UI-A11Y-0156 — Dialog A11y [ContestSubmitModal (/contests)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0156 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestSubmitModal (/contests)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nộp bài dự thi cuộc thi: Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestSubmitModal (/contests) thông qua nút 'Submit Entry' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận (Press Escape ở trạng thái idle).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestSubmitModal (/contests)'; trigger='nút 'Submit Entry' trên thẻ cuộc thi'; Press Escape ở trạng thái idle |
| 8 | **Kết quả mong đợi** | Nhấn Escape đóng Modal nộp bài dự thi cuộc thi ngay lập tức và gỡ lớp phủ backdrop khỏi DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 157. UI-A11Y-0157 — Dialog A11y [ContestSubmitModal (/contests)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0157 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestSubmitModal (/contests)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nộp bài dự thi cuộc thi: Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestSubmitModal (/contests) thông qua nút 'Submit Entry' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) (Close modal khi trigger còn trên DOM).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestSubmitModal (/contests)'; trigger='nút 'Submit Entry' trên thẻ cuộc thi'; Close modal khi trigger còn trên DOM |
| 8 | **Kết quả mong đợi** | Sau khi ContestSubmitModal (/contests) đóng, document.activeElement quay trở lại đúng nút 'Submit Entry' trên thẻ cuộc thi đã mở nó trước đó (useDialogAccessibility L53). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 158. UI-A11Y-0158 — Dialog A11y [ContestSubmitModal (/contests)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0158 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestSubmitModal (/contests)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nộp bài dự thi cuộc thi: Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestSubmitModal (/contests) thông qua nút 'Submit Entry' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime (Trigger bị unmount khi danh sách lọc lại -> close modal).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestSubmitModal (/contests)'; trigger='nút 'Submit Entry' trên thẻ cuộc thi'; Trigger bị unmount khi danh sách lọc lại -> close modal |
| 8 | **Kết quả mong đợi** | Khi ContestSubmitModal (/contests) đóng sau khi nút 'Submit Entry' trên thẻ cuộc thi đã unmount, kiểm tra previouslyFocused?.isConnected ngăn mọi lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 159. UI-A11Y-0159 — Dialog A11y [ContestSubmitModal (/contests)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0159 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestSubmitModal (/contests)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nộp bài dự thi cuộc thi: Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestSubmitModal (/contests) thông qua nút 'Submit Entry' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab (Nút Submit đang disabled=true trong lúc gửi).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestSubmitModal (/contests)'; trigger='nút 'Submit Entry' trên thẻ cuộc thi'; Nút Submit đang disabled=true trong lúc gửi |
| 8 | **Kết quả mong đợi** | Trong Modal nộp bài dự thi cuộc thi, getFocusableElements() bỏ qua phần tử :disabled/[hidden] nên phím Tab không bị kẹt ở nút vô hiệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 160. UI-A11Y-0160 — Dialog A11y [ContestSubmitModal (/contests)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0160 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestSubmitModal (/contests)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nộp bài dự thi cuộc thi: Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestSubmitModal (/contests) thông qua nút 'Submit Entry' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ (Gõ ký tự liên tiếp làm component cha re-render).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestSubmitModal (/contests)'; trigger='nút 'Submit Entry' trên thẻ cuộc thi'; Gõ ký tự liên tiếp làm component cha re-render |
| 8 | **Kết quả mong đợi** | Khi người dùng tương tác/gõ phím trong Modal nộp bài dự thi cuộc thi, onCloseRef.current cập nhật êm mà không nhảy mất focus khỏi ô đang thao tác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 161. UI-A11Y-0161 — Dialog A11y [ContestVotingModal (/contests)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0161 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestVotingModal (/contests)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal xem và bình chọn bài dự thi: Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestVotingModal (/contests) thông qua nút 'View & Vote' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog (isOpen: false -> true).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestVotingModal (/contests)'; trigger='nút 'View & Vote' trên thẻ cuộc thi'; isOpen: false -> true |
| 8 | **Kết quả mong đợi** | Ngay khi mở Modal xem và bình chọn bài dự thi từ nút 'View & Vote' trên thẻ cuộc thi, document.activeElement chuyển vào nút đóng hoặc nút bình chọn đầu tiên bên trong dialog (useDialogAccessibility L21). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 162. UI-A11Y-0162 — Dialog A11y [ContestVotingModal (/contests)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0162 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestVotingModal (/contests)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal xem và bình chọn bài dự thi: Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestVotingModal (/contests) thông qua nút 'View & Vote' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog (Empty focusable list fallback).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestVotingModal (/contests)'; trigger='nút 'View & Vote' trên thẻ cuộc thi'; Empty focusable list fallback |
| 8 | **Kết quả mong đợi** | Trên ContestVotingModal (/contests), nếu không có phần tử con focusable thì container dialog (tabIndex=-1) nhận focus an toàn, không văng lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 163. UI-A11Y-0163 — Dialog A11y [ContestVotingModal (/contests)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0163 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestVotingModal (/contests)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal xem và bình chọn bài dự thi: Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestVotingModal (/contests) thông qua nút 'View & Vote' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) (Active = lastElement -> press Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestVotingModal (/contests)'; trigger='nút 'View & Vote' trên thẻ cuộc thi'; Active = lastElement -> press Tab |
| 8 | **Kết quả mong đợi** | Trong Modal xem và bình chọn bài dự thi, nhấn Tab ở nút cuối cùng gọi preventDefault() và đưa focus quay về nút đóng hoặc nút bình chọn đầu tiên, không lọt ra trang nền. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 164. UI-A11Y-0164 — Dialog A11y [ContestVotingModal (/contests)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0164 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestVotingModal (/contests)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal xem và bình chọn bài dự thi: Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestVotingModal (/contests) thông qua nút 'View & Vote' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) (Active = firstElement -> press Shift+Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestVotingModal (/contests)'; trigger='nút 'View & Vote' trên thẻ cuộc thi'; Active = firstElement -> press Shift+Tab |
| 8 | **Kết quả mong đợi** | Trong Modal xem và bình chọn bài dự thi, nhấn Shift+Tab tại nút đóng hoặc nút bình chọn đầu tiên vòng focus ngược về điều khiển cuối cùng của modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 165. UI-A11Y-0165 — Dialog A11y [ContestVotingModal (/contests)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0165 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestVotingModal (/contests)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal xem và bình chọn bài dự thi: Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestVotingModal (/contests) thông qua nút 'View & Vote' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal (Programmatic external focus -> press Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestVotingModal (/contests)'; trigger='nút 'View & Vote' trên thẻ cuộc thi'; Programmatic external focus -> press Tab |
| 8 | **Kết quả mong đợi** | Khi ContestVotingModal (/contests) đang mở mà focus lệch ra ngoài, phím Tab lập tức kéo focus trở lại nút đóng hoặc nút bình chọn đầu tiên bên trong modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 166. UI-A11Y-0166 — Dialog A11y [ContestVotingModal (/contests)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0166 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestVotingModal (/contests)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal xem và bình chọn bài dự thi: Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestVotingModal (/contests) thông qua nút 'View & Vote' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận (Press Escape ở trạng thái idle).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestVotingModal (/contests)'; trigger='nút 'View & Vote' trên thẻ cuộc thi'; Press Escape ở trạng thái idle |
| 8 | **Kết quả mong đợi** | Nhấn Escape đóng Modal xem và bình chọn bài dự thi ngay lập tức và gỡ lớp phủ backdrop khỏi DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 167. UI-A11Y-0167 — Dialog A11y [ContestVotingModal (/contests)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0167 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestVotingModal (/contests)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal xem và bình chọn bài dự thi: Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestVotingModal (/contests) thông qua nút 'View & Vote' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) (Close modal khi trigger còn trên DOM).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestVotingModal (/contests)'; trigger='nút 'View & Vote' trên thẻ cuộc thi'; Close modal khi trigger còn trên DOM |
| 8 | **Kết quả mong đợi** | Sau khi ContestVotingModal (/contests) đóng, document.activeElement quay trở lại đúng nút 'View & Vote' trên thẻ cuộc thi đã mở nó trước đó (useDialogAccessibility L53). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 168. UI-A11Y-0168 — Dialog A11y [ContestVotingModal (/contests)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0168 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestVotingModal (/contests)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal xem và bình chọn bài dự thi: Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestVotingModal (/contests) thông qua nút 'View & Vote' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime (Trigger bị unmount khi danh sách lọc lại -> close modal).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestVotingModal (/contests)'; trigger='nút 'View & Vote' trên thẻ cuộc thi'; Trigger bị unmount khi danh sách lọc lại -> close modal |
| 8 | **Kết quả mong đợi** | Khi ContestVotingModal (/contests) đóng sau khi nút 'View & Vote' trên thẻ cuộc thi đã unmount, kiểm tra previouslyFocused?.isConnected ngăn mọi lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 169. UI-A11Y-0169 — Dialog A11y [ContestVotingModal (/contests)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0169 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestVotingModal (/contests)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal xem và bình chọn bài dự thi: Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestVotingModal (/contests) thông qua nút 'View & Vote' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab (Nút Submit đang disabled=true trong lúc gửi).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestVotingModal (/contests)'; trigger='nút 'View & Vote' trên thẻ cuộc thi'; Nút Submit đang disabled=true trong lúc gửi |
| 8 | **Kết quả mong đợi** | Trong Modal xem và bình chọn bài dự thi, getFocusableElements() bỏ qua phần tử :disabled/[hidden] nên phím Tab không bị kẹt ở nút vô hiệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 170. UI-A11Y-0170 — Dialog A11y [ContestVotingModal (/contests)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0170 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestVotingModal (/contests)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal xem và bình chọn bài dự thi: Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestVotingModal (/contests) thông qua nút 'View & Vote' trên thẻ cuộc thi.<br>2. Thực hiện thao tác bàn phím: Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ (Gõ ký tự liên tiếp làm component cha re-render).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestVotingModal (/contests)'; trigger='nút 'View & Vote' trên thẻ cuộc thi'; Gõ ký tự liên tiếp làm component cha re-render |
| 8 | **Kết quả mong đợi** | Khi người dùng tương tác/gõ phím trong Modal xem và bình chọn bài dự thi, onCloseRef.current cập nhật êm mà không nhảy mất focus khỏi ô đang thao tác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 171. UI-A11Y-0171 — Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0171 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nhập email bình chọn cho Guest: Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestGuestVoteModal (/contests/:id) thông qua nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập.<br>2. Thực hiện thao tác bàn phím: Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog (isOpen: false -> true).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestGuestVoteModal (/contests/:id)'; trigger='nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập'; isOpen: false -> true |
| 8 | **Kết quả mong đợi** | Ngay khi mở Modal nhập email bình chọn cho Guest từ nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập, document.activeElement chuyển vào ô nhập email khách bình chọn bên trong dialog (useDialogAccessibility L21). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 172. UI-A11Y-0172 — Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0172 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nhập email bình chọn cho Guest: Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestGuestVoteModal (/contests/:id) thông qua nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập.<br>2. Thực hiện thao tác bàn phím: Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog (Empty focusable list fallback).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestGuestVoteModal (/contests/:id)'; trigger='nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập'; Empty focusable list fallback |
| 8 | **Kết quả mong đợi** | Trên ContestGuestVoteModal (/contests/:id), nếu không có phần tử con focusable thì container dialog (tabIndex=-1) nhận focus an toàn, không văng lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 173. UI-A11Y-0173 — Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0173 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nhập email bình chọn cho Guest: Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestGuestVoteModal (/contests/:id) thông qua nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập.<br>2. Thực hiện thao tác bàn phím: Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) (Active = lastElement -> press Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestGuestVoteModal (/contests/:id)'; trigger='nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập'; Active = lastElement -> press Tab |
| 8 | **Kết quả mong đợi** | Trong Modal nhập email bình chọn cho Guest, nhấn Tab ở nút cuối cùng gọi preventDefault() và đưa focus quay về ô nhập email khách bình chọn, không lọt ra trang nền. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 174. UI-A11Y-0174 — Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0174 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nhập email bình chọn cho Guest: Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestGuestVoteModal (/contests/:id) thông qua nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập.<br>2. Thực hiện thao tác bàn phím: Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) (Active = firstElement -> press Shift+Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestGuestVoteModal (/contests/:id)'; trigger='nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập'; Active = firstElement -> press Shift+Tab |
| 8 | **Kết quả mong đợi** | Trong Modal nhập email bình chọn cho Guest, nhấn Shift+Tab tại ô nhập email khách bình chọn vòng focus ngược về điều khiển cuối cùng của modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 175. UI-A11Y-0175 — Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0175 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nhập email bình chọn cho Guest: Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestGuestVoteModal (/contests/:id) thông qua nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập.<br>2. Thực hiện thao tác bàn phím: Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal (Programmatic external focus -> press Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestGuestVoteModal (/contests/:id)'; trigger='nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập'; Programmatic external focus -> press Tab |
| 8 | **Kết quả mong đợi** | Khi ContestGuestVoteModal (/contests/:id) đang mở mà focus lệch ra ngoài, phím Tab lập tức kéo focus trở lại ô nhập email khách bình chọn bên trong modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 176. UI-A11Y-0176 — Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0176 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nhập email bình chọn cho Guest: Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestGuestVoteModal (/contests/:id) thông qua nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập.<br>2. Thực hiện thao tác bàn phím: Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận (Press Escape ở trạng thái idle).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestGuestVoteModal (/contests/:id)'; trigger='nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập'; Press Escape ở trạng thái idle |
| 8 | **Kết quả mong đợi** | Nhấn Escape đóng Modal nhập email bình chọn cho Guest ngay lập tức và gỡ lớp phủ backdrop khỏi DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 177. UI-A11Y-0177 — Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0177 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nhập email bình chọn cho Guest: Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestGuestVoteModal (/contests/:id) thông qua nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập.<br>2. Thực hiện thao tác bàn phím: Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) (Close modal khi trigger còn trên DOM).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestGuestVoteModal (/contests/:id)'; trigger='nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập'; Close modal khi trigger còn trên DOM |
| 8 | **Kết quả mong đợi** | Sau khi ContestGuestVoteModal (/contests/:id) đóng, document.activeElement quay trở lại đúng nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập đã mở nó trước đó (useDialogAccessibility L53). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 178. UI-A11Y-0178 — Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0178 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nhập email bình chọn cho Guest: Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestGuestVoteModal (/contests/:id) thông qua nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập.<br>2. Thực hiện thao tác bàn phím: Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime (Trigger bị unmount khi danh sách lọc lại -> close modal).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestGuestVoteModal (/contests/:id)'; trigger='nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập'; Trigger bị unmount khi danh sách lọc lại -> close modal |
| 8 | **Kết quả mong đợi** | Khi ContestGuestVoteModal (/contests/:id) đóng sau khi nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập đã unmount, kiểm tra previouslyFocused?.isConnected ngăn mọi lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 179. UI-A11Y-0179 — Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0179 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nhập email bình chọn cho Guest: Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestGuestVoteModal (/contests/:id) thông qua nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập.<br>2. Thực hiện thao tác bàn phím: Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab (Nút Submit đang disabled=true trong lúc gửi).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestGuestVoteModal (/contests/:id)'; trigger='nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập'; Nút Submit đang disabled=true trong lúc gửi |
| 8 | **Kết quả mong đợi** | Trong Modal nhập email bình chọn cho Guest, getFocusableElements() bỏ qua phần tử :disabled/[hidden] nên phím Tab không bị kẹt ở nút vô hiệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 180. UI-A11Y-0180 — Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0180 |
| 3 | **Tên kiểm thử** | Dialog A11y [ContestGuestVoteModal (/contests/:id)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal nhập email bình chọn cho Guest: Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở ContestGuestVoteModal (/contests/:id) thông qua nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập.<br>2. Thực hiện thao tác bàn phím: Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ (Gõ ký tự liên tiếp làm component cha re-render).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='ContestGuestVoteModal (/contests/:id)'; trigger='nút 'Vote' trên thẻ bài dự thi khi chưa đăng nhập'; Gõ ký tự liên tiếp làm component cha re-render |
| 8 | **Kết quả mong đợi** | Khi người dùng tương tác/gõ phím trong Modal nhập email bình chọn cho Guest, onCloseRef.current cập nhật êm mà không nhảy mất focus khỏi ô đang thao tác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 181. UI-A11Y-0181 — Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0181]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 181 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0181 |
| 3 | **Tên kiểm thử** | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0181] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal tạo/chỉnh sửa công thức & mẹo cá nhân: Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở MyRecipes Create/Edit Modal (/my-recipes) thông qua nút 'New Recipe' / 'Edit' trên MyRecipesPage.<br>2. Thực hiện thao tác bàn phím: Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog (isOpen: false -> true).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='MyRecipes Create/Edit Modal (/my-recipes)'; trigger='nút 'New Recipe' / 'Edit' trên MyRecipesPage'; isOpen: false -> true |
| 8 | **Kết quả mong đợi** | Ngay khi mở Modal tạo/chỉnh sửa công thức & mẹo cá nhân từ nút 'New Recipe' / 'Edit' trên MyRecipesPage, document.activeElement chuyển vào ô nhập tiêu đề công thức/mẹo bên trong dialog (useDialogAccessibility L21). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 182. UI-A11Y-0182 — Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0182]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 182 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0182 |
| 3 | **Tên kiểm thử** | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0182] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal tạo/chỉnh sửa công thức & mẹo cá nhân: Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở MyRecipes Create/Edit Modal (/my-recipes) thông qua nút 'New Recipe' / 'Edit' trên MyRecipesPage.<br>2. Thực hiện thao tác bàn phím: Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog (Empty focusable list fallback).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='MyRecipes Create/Edit Modal (/my-recipes)'; trigger='nút 'New Recipe' / 'Edit' trên MyRecipesPage'; Empty focusable list fallback |
| 8 | **Kết quả mong đợi** | Trên MyRecipes Create/Edit Modal (/my-recipes), nếu không có phần tử con focusable thì container dialog (tabIndex=-1) nhận focus an toàn, không văng lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 183. UI-A11Y-0183 — Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0183]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 183 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0183 |
| 3 | **Tên kiểm thử** | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0183] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal tạo/chỉnh sửa công thức & mẹo cá nhân: Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở MyRecipes Create/Edit Modal (/my-recipes) thông qua nút 'New Recipe' / 'Edit' trên MyRecipesPage.<br>2. Thực hiện thao tác bàn phím: Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) (Active = lastElement -> press Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='MyRecipes Create/Edit Modal (/my-recipes)'; trigger='nút 'New Recipe' / 'Edit' trên MyRecipesPage'; Active = lastElement -> press Tab |
| 8 | **Kết quả mong đợi** | Trong Modal tạo/chỉnh sửa công thức & mẹo cá nhân, nhấn Tab ở nút cuối cùng gọi preventDefault() và đưa focus quay về ô nhập tiêu đề công thức/mẹo, không lọt ra trang nền. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 184. UI-A11Y-0184 — Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0184]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 184 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0184 |
| 3 | **Tên kiểm thử** | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0184] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal tạo/chỉnh sửa công thức & mẹo cá nhân: Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở MyRecipes Create/Edit Modal (/my-recipes) thông qua nút 'New Recipe' / 'Edit' trên MyRecipesPage.<br>2. Thực hiện thao tác bàn phím: Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) (Active = firstElement -> press Shift+Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='MyRecipes Create/Edit Modal (/my-recipes)'; trigger='nút 'New Recipe' / 'Edit' trên MyRecipesPage'; Active = firstElement -> press Shift+Tab |
| 8 | **Kết quả mong đợi** | Trong Modal tạo/chỉnh sửa công thức & mẹo cá nhân, nhấn Shift+Tab tại ô nhập tiêu đề công thức/mẹo vòng focus ngược về điều khiển cuối cùng của modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 185. UI-A11Y-0185 — Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0185]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 185 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0185 |
| 3 | **Tên kiểm thử** | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0185] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal tạo/chỉnh sửa công thức & mẹo cá nhân: Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở MyRecipes Create/Edit Modal (/my-recipes) thông qua nút 'New Recipe' / 'Edit' trên MyRecipesPage.<br>2. Thực hiện thao tác bàn phím: Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal (Programmatic external focus -> press Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='MyRecipes Create/Edit Modal (/my-recipes)'; trigger='nút 'New Recipe' / 'Edit' trên MyRecipesPage'; Programmatic external focus -> press Tab |
| 8 | **Kết quả mong đợi** | Khi MyRecipes Create/Edit Modal (/my-recipes) đang mở mà focus lệch ra ngoài, phím Tab lập tức kéo focus trở lại ô nhập tiêu đề công thức/mẹo bên trong modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 186. UI-A11Y-0186 — Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0186]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 186 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0186 |
| 3 | **Tên kiểm thử** | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0186] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal tạo/chỉnh sửa công thức & mẹo cá nhân: Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở MyRecipes Create/Edit Modal (/my-recipes) thông qua nút 'New Recipe' / 'Edit' trên MyRecipesPage.<br>2. Thực hiện thao tác bàn phím: Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận (Press Escape ở trạng thái idle).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='MyRecipes Create/Edit Modal (/my-recipes)'; trigger='nút 'New Recipe' / 'Edit' trên MyRecipesPage'; Press Escape ở trạng thái idle |
| 8 | **Kết quả mong đợi** | Nhấn Escape đóng Modal tạo/chỉnh sửa công thức & mẹo cá nhân ngay lập tức và gỡ lớp phủ backdrop khỏi DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 187. UI-A11Y-0187 — Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0187]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 187 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0187 |
| 3 | **Tên kiểm thử** | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0187] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal tạo/chỉnh sửa công thức & mẹo cá nhân: Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở MyRecipes Create/Edit Modal (/my-recipes) thông qua nút 'New Recipe' / 'Edit' trên MyRecipesPage.<br>2. Thực hiện thao tác bàn phím: Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) (Close modal khi trigger còn trên DOM).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='MyRecipes Create/Edit Modal (/my-recipes)'; trigger='nút 'New Recipe' / 'Edit' trên MyRecipesPage'; Close modal khi trigger còn trên DOM |
| 8 | **Kết quả mong đợi** | Sau khi MyRecipes Create/Edit Modal (/my-recipes) đóng, document.activeElement quay trở lại đúng nút 'New Recipe' / 'Edit' trên MyRecipesPage đã mở nó trước đó (useDialogAccessibility L53). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 188. UI-A11Y-0188 — Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0188]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 188 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0188 |
| 3 | **Tên kiểm thử** | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0188] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal tạo/chỉnh sửa công thức & mẹo cá nhân: Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở MyRecipes Create/Edit Modal (/my-recipes) thông qua nút 'New Recipe' / 'Edit' trên MyRecipesPage.<br>2. Thực hiện thao tác bàn phím: Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime (Trigger bị unmount khi danh sách lọc lại -> close modal).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='MyRecipes Create/Edit Modal (/my-recipes)'; trigger='nút 'New Recipe' / 'Edit' trên MyRecipesPage'; Trigger bị unmount khi danh sách lọc lại -> close modal |
| 8 | **Kết quả mong đợi** | Khi MyRecipes Create/Edit Modal (/my-recipes) đóng sau khi nút 'New Recipe' / 'Edit' trên MyRecipesPage đã unmount, kiểm tra previouslyFocused?.isConnected ngăn mọi lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 189. UI-A11Y-0189 — Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0189]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 189 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0189 |
| 3 | **Tên kiểm thử** | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0189] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal tạo/chỉnh sửa công thức & mẹo cá nhân: Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở MyRecipes Create/Edit Modal (/my-recipes) thông qua nút 'New Recipe' / 'Edit' trên MyRecipesPage.<br>2. Thực hiện thao tác bàn phím: Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab (Nút Submit đang disabled=true trong lúc gửi).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='MyRecipes Create/Edit Modal (/my-recipes)'; trigger='nút 'New Recipe' / 'Edit' trên MyRecipesPage'; Nút Submit đang disabled=true trong lúc gửi |
| 8 | **Kết quả mong đợi** | Trong Modal tạo/chỉnh sửa công thức & mẹo cá nhân, getFocusableElements() bỏ qua phần tử :disabled/[hidden] nên phím Tab không bị kẹt ở nút vô hiệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 190. UI-A11Y-0190 — Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0190]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 190 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0190 |
| 3 | **Tên kiểm thử** | Dialog A11y [MyRecipes Create/Edit Modal (/my-recipes)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0190] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal tạo/chỉnh sửa công thức & mẹo cá nhân: Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở MyRecipes Create/Edit Modal (/my-recipes) thông qua nút 'New Recipe' / 'Edit' trên MyRecipesPage.<br>2. Thực hiện thao tác bàn phím: Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ (Gõ ký tự liên tiếp làm component cha re-render).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='MyRecipes Create/Edit Modal (/my-recipes)'; trigger='nút 'New Recipe' / 'Edit' trên MyRecipesPage'; Gõ ký tự liên tiếp làm component cha re-render |
| 8 | **Kết quả mong đợi** | Khi người dùng tương tác/gõ phím trong Modal tạo/chỉnh sửa công thức & mẹo cá nhân, onCloseRef.current cập nhật êm mà không nhảy mất focus khỏi ô đang thao tác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 191. UI-A11Y-0191 — Dialog A11y [AnnouncementCitationModal (/announcements)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0191]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 191 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0191 |
| 3 | **Tên kiểm thử** | Dialog A11y [AnnouncementCitationModal (/announcements)] — Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog [UI-A11Y-0191] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal đọc toàn văn bản tin vinh danh: Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở AnnouncementCitationModal (/announcements) thông qua thẻ bản tin hoặc nút 'Inspect Latest Winner'.<br>2. Thực hiện thao tác bàn phím: Khi mở modal: tự động đưa focus vào phần tử tương tác đầu tiên bên trong dialog (isOpen: false -> true).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='AnnouncementCitationModal (/announcements)'; trigger='thẻ bản tin hoặc nút 'Inspect Latest Winner''; isOpen: false -> true |
| 8 | **Kết quả mong đợi** | Ngay khi mở Modal đọc toàn văn bản tin vinh danh từ thẻ bản tin hoặc nút 'Inspect Latest Winner', document.activeElement chuyển vào nút Close trong hộp thoại trích dẫn bên trong dialog (useDialogAccessibility L21). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 192. UI-A11Y-0192 — Dialog A11y [AnnouncementCitationModal (/announcements)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0192]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 192 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0192 |
| 3 | **Tên kiểm thử** | Dialog A11y [AnnouncementCitationModal (/announcements)] — Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog [UI-A11Y-0192] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal đọc toàn văn bản tin vinh danh: Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở AnnouncementCitationModal (/announcements) thông qua thẻ bản tin hoặc nút 'Inspect Latest Winner'.<br>2. Thực hiện thao tác bàn phím: Khi tất cả điều khiển con tạm thời không focus được: focus rơi an toàn vào container dialog (Empty focusable list fallback).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='AnnouncementCitationModal (/announcements)'; trigger='thẻ bản tin hoặc nút 'Inspect Latest Winner''; Empty focusable list fallback |
| 8 | **Kết quả mong đợi** | Trên AnnouncementCitationModal (/announcements), nếu không có phần tử con focusable thì container dialog (tabIndex=-1) nhận focus an toàn, không văng lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 193. UI-A11Y-0193 — Dialog A11y [AnnouncementCitationModal (/announcements)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0193]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 193 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0193 |
| 3 | **Tên kiểm thử** | Dialog A11y [AnnouncementCitationModal (/announcements)] — Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) [UI-A11Y-0193] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal đọc toàn văn bản tin vinh danh: Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở AnnouncementCitationModal (/announcements) thông qua thẻ bản tin hoặc nút 'Inspect Latest Winner'.<br>2. Thực hiện thao tác bàn phím: Nhấn Tab tại phần tử focusable cuối cùng vòng focus mượt về phần tử đầu tiên (Focus Trap xuôi) (Active = lastElement -> press Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='AnnouncementCitationModal (/announcements)'; trigger='thẻ bản tin hoặc nút 'Inspect Latest Winner''; Active = lastElement -> press Tab |
| 8 | **Kết quả mong đợi** | Trong Modal đọc toàn văn bản tin vinh danh, nhấn Tab ở nút cuối cùng gọi preventDefault() và đưa focus quay về nút Close trong hộp thoại trích dẫn, không lọt ra trang nền. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 194. UI-A11Y-0194 — Dialog A11y [AnnouncementCitationModal (/announcements)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0194]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 194 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0194 |
| 3 | **Tên kiểm thử** | Dialog A11y [AnnouncementCitationModal (/announcements)] — Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) [UI-A11Y-0194] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal đọc toàn văn bản tin vinh danh: Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở AnnouncementCitationModal (/announcements) thông qua thẻ bản tin hoặc nút 'Inspect Latest Winner'.<br>2. Thực hiện thao tác bàn phím: Nhấn Shift+Tab tại phần tử đầu tiên vòng focus ngược về phần tử cuối cùng (Focus Trap ngược) (Active = firstElement -> press Shift+Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='AnnouncementCitationModal (/announcements)'; trigger='thẻ bản tin hoặc nút 'Inspect Latest Winner''; Active = firstElement -> press Shift+Tab |
| 8 | **Kết quả mong đợi** | Trong Modal đọc toàn văn bản tin vinh danh, nhấn Shift+Tab tại nút Close trong hộp thoại trích dẫn vòng focus ngược về điều khiển cuối cùng của modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 195. UI-A11Y-0195 — Dialog A11y [AnnouncementCitationModal (/announcements)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0195]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 195 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0195 |
| 3 | **Tên kiểm thử** | Dialog A11y [AnnouncementCitationModal (/announcements)] — Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal [UI-A11Y-0195] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal đọc toàn văn bản tin vinh danh: Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở AnnouncementCitationModal (/announcements) thông qua thẻ bản tin hoặc nút 'Inspect Latest Winner'.<br>2. Thực hiện thao tác bàn phím: Nếu focus bị đẩy ra ngoài dialog (!dialog.contains(activeElement)): nhấn Tab kéo focus trở lại modal (Programmatic external focus -> press Tab).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='AnnouncementCitationModal (/announcements)'; trigger='thẻ bản tin hoặc nút 'Inspect Latest Winner''; Programmatic external focus -> press Tab |
| 8 | **Kết quả mong đợi** | Khi AnnouncementCitationModal (/announcements) đang mở mà focus lệch ra ngoài, phím Tab lập tức kéo focus trở lại nút Close trong hộp thoại trích dẫn bên trong modal. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 196. UI-A11Y-0196 — Dialog A11y [AnnouncementCitationModal (/announcements)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0196]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 196 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0196 |
| 3 | **Tên kiểm thử** | Dialog A11y [AnnouncementCitationModal (/announcements)] — Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận [UI-A11Y-0196] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal đọc toàn văn bản tin vinh danh: Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở AnnouncementCitationModal (/announcements) thông qua thẻ bản tin hoặc nút 'Inspect Latest Winner'.<br>2. Thực hiện thao tác bàn phím: Nhấn phím Escape gọi onClose() và đóng modal sạch sẽ khi không bận (Press Escape ở trạng thái idle).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='AnnouncementCitationModal (/announcements)'; trigger='thẻ bản tin hoặc nút 'Inspect Latest Winner''; Press Escape ở trạng thái idle |
| 8 | **Kết quả mong đợi** | Nhấn Escape đóng Modal đọc toàn văn bản tin vinh danh ngay lập tức và gỡ lớp phủ backdrop khỏi DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 197. UI-A11Y-0197 — Dialog A11y [AnnouncementCitationModal (/announcements)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0197]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 197 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0197 |
| 3 | **Tên kiểm thử** | Dialog A11y [AnnouncementCitationModal (/announcements)] — Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) [UI-A11Y-0197] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal đọc toàn văn bản tin vinh danh: Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused). |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở AnnouncementCitationModal (/announcements) thông qua thẻ bản tin hoặc nút 'Inspect Latest Winner'.<br>2. Thực hiện thao tác bàn phím: Sau khi đóng modal: trả focus chính xác về nút kích hoạt ban đầu (previouslyFocused) (Close modal khi trigger còn trên DOM).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='AnnouncementCitationModal (/announcements)'; trigger='thẻ bản tin hoặc nút 'Inspect Latest Winner''; Close modal khi trigger còn trên DOM |
| 8 | **Kết quả mong đợi** | Sau khi AnnouncementCitationModal (/announcements) đóng, document.activeElement quay trở lại đúng thẻ bản tin hoặc nút 'Inspect Latest Winner' đã mở nó trước đó (useDialogAccessibility L53). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 198. UI-A11Y-0198 — Dialog A11y [AnnouncementCitationModal (/announcements)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0198]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 198 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0198 |
| 3 | **Tên kiểm thử** | Dialog A11y [AnnouncementCitationModal (/announcements)] — Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime [UI-A11Y-0198] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal đọc toàn văn bản tin vinh danh: Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở AnnouncementCitationModal (/announcements) thông qua thẻ bản tin hoặc nút 'Inspect Latest Winner'.<br>2. Thực hiện thao tác bàn phím: Nếu nút kích hoạt ban đầu đã bị gỡ khỏi DOM (isConnected=false): đóng modal không văng lỗi runtime (Trigger bị unmount khi danh sách lọc lại -> close modal).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='AnnouncementCitationModal (/announcements)'; trigger='thẻ bản tin hoặc nút 'Inspect Latest Winner''; Trigger bị unmount khi danh sách lọc lại -> close modal |
| 8 | **Kết quả mong đợi** | Khi AnnouncementCitationModal (/announcements) đóng sau khi thẻ bản tin hoặc nút 'Inspect Latest Winner' đã unmount, kiểm tra previouslyFocused?.isConnected ngăn mọi lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 199. UI-A11Y-0199 — Dialog A11y [AnnouncementCitationModal (/announcements)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0199]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 199 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0199 |
| 3 | **Tên kiểm thử** | Dialog A11y [AnnouncementCitationModal (/announcements)] — Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab [UI-A11Y-0199] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal đọc toàn văn bản tin vinh danh: Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở AnnouncementCitationModal (/announcements) thông qua thẻ bản tin hoặc nút 'Inspect Latest Winner'.<br>2. Thực hiện thao tác bàn phím: Các nút bị :disabled hoặc mang thuộc tính [hidden] bị loại khỏi vòng lặp Tab (Nút Submit đang disabled=true trong lúc gửi).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='AnnouncementCitationModal (/announcements)'; trigger='thẻ bản tin hoặc nút 'Inspect Latest Winner''; Nút Submit đang disabled=true trong lúc gửi |
| 8 | **Kết quả mong đợi** | Trong Modal đọc toàn văn bản tin vinh danh, getFocusableElements() bỏ qua phần tử :disabled/[hidden] nên phím Tab không bị kẹt ở nút vô hiệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |

### 200. UI-A11Y-0200 — Dialog A11y [AnnouncementCitationModal (/announcements)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0200]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 200 |
| 2 | **ID/Mã kiểm thử** | UI-A11Y-0200 |
| 3 | **Tên kiểm thử** | Dialog A11y [AnnouncementCitationModal (/announcements)] — Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ [UI-A11Y-0200] |
| 4 | **Mô tả kiểm thử** | Kiểm thử hook useDialogAccessibility trên Modal đọc toàn văn bản tin vinh danh: Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ. |
| 5 | **Môi trường kiểm thử** | Playwright + axe-core / Vitest + Testing Library; giả lập viewport 360x800, 768x1024, 1280x800, browser zoom 200%, prefers-reduced-motion: reduce, điều hướng hoàn toàn bằng bàn phím không dùng chuột. |
| 6 | **Các bước thực hiện** | 1. Mở AnnouncementCitationModal (/announcements) thông qua thẻ bản tin hoặc nút 'Inspect Latest Winner'.<br>2. Thực hiện thao tác bàn phím: Cập nhật callback onClose mới qua onCloseRef không làm chạy lại useEffect reset mất vị trí con trỏ (Gõ ký tự liên tiếp làm component cha re-render).<br>3. Xác minh document.activeElement và vòng đời đóng/mở hộp thoại. |
| 7 | **Dữ liệu để kiểm thử** | modal='AnnouncementCitationModal (/announcements)'; trigger='thẻ bản tin hoặc nút 'Inspect Latest Winner''; Gõ ký tự liên tiếp làm component cha re-render |
| 8 | **Kết quả mong đợi** | Khi người dùng tương tác/gõ phím trong Modal đọc toàn văn bản tin vinh danh, onCloseRef.current cập nhật êm mà không nhảy mất focus khỏi ô đang thao tác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu useDialogAccessibility.js, luxury-tokens.css, custom.css, AGENTS.md mục 6 Accessibility. |
