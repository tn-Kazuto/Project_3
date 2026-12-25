# UI-TIPS — Trang mẹo nấu ăn `/tips`, bộ lọc, phân trang & modal xem trước 30%

- **Service / Ứng dụng:** `11-frontend` — React 18 + Vite SPA (`frontend/src/`)
- **Phạm vi trang & thành phần:** `RecipesPage (initialTab='tips')`, `AtelierDropdown`, `PreviewGateCard`, `splitHalfText`, `tipApi`
- **Mã nguồn đối chiếu:** `frontend/src/pages/public/RecipesPage.jsx`, `frontend/src/utils/contentPreview.js`, `frontend/src/services/api.js`
- **Fixture chuẩn:** Guest / Member active / Member expired; biên phân trang 1/12/13/24 bản ghi; kẹp `currentPage > maxPage`; modal Free vs Paid 30% và kiểm toán đồng bộ `initialTab` khi chuyển SPA route.
- **Tổng số test case:** **180** (`Critical`: 78 · `Major`: 93 · `Minor`: 9)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `UI-TIPS-0001` | /tips [Guest] — Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips') [UI-TIPS-0001] | Critical | Untested |
| 2 | `UI-TIPS-0002` | /tips [Guest] — Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms [UI-TIPS-0002] | Critical | Untested |
| 3 | `UI-TIPS-0003` | /tips [Guest] — Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController [UI-TIPS-0003] | Critical | Untested |
| 4 | `UI-TIPS-0004` | /tips [Guest] — Lọc Access Tier = Free (isFreeOnly=true) trên /tips [UI-TIPS-0004] | Major | Untested |
| 5 | `UI-TIPS-0005` | /tips [Guest] — Lọc Access Tier = Members (isFreeOnly=false) trên /tips [UI-TIPS-0005] | Major | Untested |
| 6 | `UI-TIPS-0006` | /tips [Guest] — Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian) [UI-TIPS-0006] | Major | Untested |
| 7 | `UI-TIPS-0007` | /tips [Guest] — Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục [UI-TIPS-0007] | Major | Untested |
| 8 | `UI-TIPS-0008` | /tips [Guest] — Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên [UI-TIPS-0008] | Major | Untested |
| 9 | `UI-TIPS-0009` | /tips [Guest] — Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1) [UI-TIPS-0009] | Minor | Untested |
| 10 | `UI-TIPS-0010` | /tips [Guest] — Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả [UI-TIPS-0010] | Major | Untested |
| 11 | `UI-TIPS-0011` | /tips [Guest] — API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc [UI-TIPS-0011] | Major | Untested |
| 12 | `UI-TIPS-0012` | /tips [Guest] — API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi [UI-TIPS-0012] | Critical | Untested |
| 13 | `UI-TIPS-0013` | /tips [Guest] — Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới [UI-TIPS-0013] | Minor | Untested |
| 14 | `UI-TIPS-0014` | /tips [Guest] — Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount } [UI-TIPS-0014] | Major | Untested |
| 15 | `UI-TIPS-0015` | /tips [Guest] — Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>') [UI-TIPS-0015] | Critical | Untested |
| 16 | `UI-TIPS-0016` | /tips [Guest] — Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips [UI-TIPS-0016] | Major | Untested |
| 17 | `UI-TIPS-0017` | /tips [Guest] — Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips [UI-TIPS-0017] | Major | Untested |
| 18 | `UI-TIPS-0018` | /tips [Guest] — Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar [UI-TIPS-0018] | Critical | Untested |
| 19 | `UI-TIPS-0019` | /tips [Guest] — Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true) [UI-TIPS-0019] | Critical | Untested |
| 20 | `UI-TIPS-0020` | /tips [Guest] — Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò [UI-TIPS-0020] | Critical | Untested |
| 21 | `UI-TIPS-0021` | /tips [Guest] — Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape [UI-TIPS-0021] | Major | Untested |
| 22 | `UI-TIPS-0022` | /tips [Guest] — Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal [UI-TIPS-0022] | Major | Untested |
| 23 | `UI-TIPS-0023` | /tips [Guest] — Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching') [UI-TIPS-0023] | Minor | Untested |
| 24 | `UI-TIPS-0024` | /tips [Guest] — Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)> [UI-TIPS-0024] | Critical | Untested |
| 25 | `UI-TIPS-0025` | /tips [Guest] — Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl [UI-TIPS-0025] | Critical | Untested |
| 26 | `UI-TIPS-0026` | /tips [Guest] — Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí [UI-TIPS-0026] | Major | Untested |
| 27 | `UI-TIPS-0027` | /tips [Guest] — Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi [UI-TIPS-0027] | Critical | Untested |
| 28 | `UI-TIPS-0028` | /tips [Guest] — Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính [UI-TIPS-0028] | Major | Untested |
| 29 | `UI-TIPS-0029` | /tips [Guest] — Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px [UI-TIPS-0029] | Major | Untested |
| 30 | `UI-TIPS-0030` | /tips [Guest] — Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím [UI-TIPS-0030] | Major | Untested |
| 31 | `UI-TIPS-0031` | /tips [Member active] — Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips') [UI-TIPS-0031] | Critical | Untested |
| 32 | `UI-TIPS-0032` | /tips [Member active] — Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms [UI-TIPS-0032] | Critical | Untested |
| 33 | `UI-TIPS-0033` | /tips [Member active] — Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController [UI-TIPS-0033] | Critical | Untested |
| 34 | `UI-TIPS-0034` | /tips [Member active] — Lọc Access Tier = Free (isFreeOnly=true) trên /tips [UI-TIPS-0034] | Major | Untested |
| 35 | `UI-TIPS-0035` | /tips [Member active] — Lọc Access Tier = Members (isFreeOnly=false) trên /tips [UI-TIPS-0035] | Major | Untested |
| 36 | `UI-TIPS-0036` | /tips [Member active] — Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian) [UI-TIPS-0036] | Major | Untested |
| 37 | `UI-TIPS-0037` | /tips [Member active] — Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục [UI-TIPS-0037] | Major | Untested |
| 38 | `UI-TIPS-0038` | /tips [Member active] — Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên [UI-TIPS-0038] | Major | Untested |
| 39 | `UI-TIPS-0039` | /tips [Member active] — Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1) [UI-TIPS-0039] | Minor | Untested |
| 40 | `UI-TIPS-0040` | /tips [Member active] — Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả [UI-TIPS-0040] | Major | Untested |
| 41 | `UI-TIPS-0041` | /tips [Member active] — API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc [UI-TIPS-0041] | Major | Untested |
| 42 | `UI-TIPS-0042` | /tips [Member active] — API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi [UI-TIPS-0042] | Critical | Untested |
| 43 | `UI-TIPS-0043` | /tips [Member active] — Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới [UI-TIPS-0043] | Minor | Untested |
| 44 | `UI-TIPS-0044` | /tips [Member active] — Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount } [UI-TIPS-0044] | Major | Untested |
| 45 | `UI-TIPS-0045` | /tips [Member active] — Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>') [UI-TIPS-0045] | Critical | Untested |
| 46 | `UI-TIPS-0046` | /tips [Member active] — Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips [UI-TIPS-0046] | Major | Untested |
| 47 | `UI-TIPS-0047` | /tips [Member active] — Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips [UI-TIPS-0047] | Major | Untested |
| 48 | `UI-TIPS-0048` | /tips [Member active] — Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar [UI-TIPS-0048] | Critical | Untested |
| 49 | `UI-TIPS-0049` | /tips [Member active] — Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true) [UI-TIPS-0049] | Critical | Untested |
| 50 | `UI-TIPS-0050` | /tips [Member active] — Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò [UI-TIPS-0050] | Critical | Untested |
| 51 | `UI-TIPS-0051` | /tips [Member active] — Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape [UI-TIPS-0051] | Major | Untested |
| 52 | `UI-TIPS-0052` | /tips [Member active] — Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal [UI-TIPS-0052] | Major | Untested |
| 53 | `UI-TIPS-0053` | /tips [Member active] — Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching') [UI-TIPS-0053] | Minor | Untested |
| 54 | `UI-TIPS-0054` | /tips [Member active] — Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)> [UI-TIPS-0054] | Critical | Untested |
| 55 | `UI-TIPS-0055` | /tips [Member active] — Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl [UI-TIPS-0055] | Critical | Untested |
| 56 | `UI-TIPS-0056` | /tips [Member active] — Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí [UI-TIPS-0056] | Major | Untested |
| 57 | `UI-TIPS-0057` | /tips [Member active] — Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi [UI-TIPS-0057] | Critical | Untested |
| 58 | `UI-TIPS-0058` | /tips [Member active] — Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính [UI-TIPS-0058] | Major | Untested |
| 59 | `UI-TIPS-0059` | /tips [Member active] — Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px [UI-TIPS-0059] | Major | Untested |
| 60 | `UI-TIPS-0060` | /tips [Member active] — Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím [UI-TIPS-0060] | Major | Untested |
| 61 | `UI-TIPS-0061` | /tips [Member expired] — Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips') [UI-TIPS-0061] | Critical | Untested |
| 62 | `UI-TIPS-0062` | /tips [Member expired] — Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms [UI-TIPS-0062] | Critical | Untested |
| 63 | `UI-TIPS-0063` | /tips [Member expired] — Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController [UI-TIPS-0063] | Critical | Untested |
| 64 | `UI-TIPS-0064` | /tips [Member expired] — Lọc Access Tier = Free (isFreeOnly=true) trên /tips [UI-TIPS-0064] | Major | Untested |
| 65 | `UI-TIPS-0065` | /tips [Member expired] — Lọc Access Tier = Members (isFreeOnly=false) trên /tips [UI-TIPS-0065] | Major | Untested |
| 66 | `UI-TIPS-0066` | /tips [Member expired] — Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian) [UI-TIPS-0066] | Major | Untested |
| 67 | `UI-TIPS-0067` | /tips [Member expired] — Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục [UI-TIPS-0067] | Major | Untested |
| 68 | `UI-TIPS-0068` | /tips [Member expired] — Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên [UI-TIPS-0068] | Major | Untested |
| 69 | `UI-TIPS-0069` | /tips [Member expired] — Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1) [UI-TIPS-0069] | Minor | Untested |
| 70 | `UI-TIPS-0070` | /tips [Member expired] — Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả [UI-TIPS-0070] | Major | Untested |
| 71 | `UI-TIPS-0071` | /tips [Member expired] — API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc [UI-TIPS-0071] | Major | Untested |
| 72 | `UI-TIPS-0072` | /tips [Member expired] — API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi [UI-TIPS-0072] | Critical | Untested |
| 73 | `UI-TIPS-0073` | /tips [Member expired] — Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới [UI-TIPS-0073] | Minor | Untested |
| 74 | `UI-TIPS-0074` | /tips [Member expired] — Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount } [UI-TIPS-0074] | Major | Untested |
| 75 | `UI-TIPS-0075` | /tips [Member expired] — Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>') [UI-TIPS-0075] | Critical | Untested |
| 76 | `UI-TIPS-0076` | /tips [Member expired] — Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips [UI-TIPS-0076] | Major | Untested |
| 77 | `UI-TIPS-0077` | /tips [Member expired] — Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips [UI-TIPS-0077] | Major | Untested |
| 78 | `UI-TIPS-0078` | /tips [Member expired] — Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar [UI-TIPS-0078] | Critical | Untested |
| 79 | `UI-TIPS-0079` | /tips [Member expired] — Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true) [UI-TIPS-0079] | Critical | Untested |
| 80 | `UI-TIPS-0080` | /tips [Member expired] — Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò [UI-TIPS-0080] | Critical | Untested |
| 81 | `UI-TIPS-0081` | /tips [Member expired] — Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape [UI-TIPS-0081] | Major | Untested |
| 82 | `UI-TIPS-0082` | /tips [Member expired] — Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal [UI-TIPS-0082] | Major | Untested |
| 83 | `UI-TIPS-0083` | /tips [Member expired] — Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching') [UI-TIPS-0083] | Minor | Untested |
| 84 | `UI-TIPS-0084` | /tips [Member expired] — Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)> [UI-TIPS-0084] | Critical | Untested |
| 85 | `UI-TIPS-0085` | /tips [Member expired] — Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl [UI-TIPS-0085] | Critical | Untested |
| 86 | `UI-TIPS-0086` | /tips [Member expired] — Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí [UI-TIPS-0086] | Major | Untested |
| 87 | `UI-TIPS-0087` | /tips [Member expired] — Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi [UI-TIPS-0087] | Critical | Untested |
| 88 | `UI-TIPS-0088` | /tips [Member expired] — Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính [UI-TIPS-0088] | Major | Untested |
| 89 | `UI-TIPS-0089` | /tips [Member expired] — Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px [UI-TIPS-0089] | Major | Untested |
| 90 | `UI-TIPS-0090` | /tips [Member expired] — Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím [UI-TIPS-0090] | Major | Untested |
| 91 | `UI-TIPS-0091` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0091] | Major | Untested |
| 92 | `UI-TIPS-0092` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0092] | Critical | Untested |
| 93 | `UI-TIPS-0093` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0093] | Critical | Untested |
| 94 | `UI-TIPS-0094` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0094] | Critical | Untested |
| 95 | `UI-TIPS-0095` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0095] | Major | Untested |
| 96 | `UI-TIPS-0096` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0096] | Major | Untested |
| 97 | `UI-TIPS-0097` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0097] | Major | Untested |
| 98 | `UI-TIPS-0098` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0098] | Critical | Untested |
| 99 | `UI-TIPS-0099` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0099] | Critical | Untested |
| 100 | `UI-TIPS-0100` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0100] | Critical | Untested |
| 101 | `UI-TIPS-0101` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0101] | Major | Untested |
| 102 | `UI-TIPS-0102` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0102] | Major | Untested |
| 103 | `UI-TIPS-0103` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0103] | Major | Untested |
| 104 | `UI-TIPS-0104` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0104] | Critical | Untested |
| 105 | `UI-TIPS-0105` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0105] | Critical | Untested |
| 106 | `UI-TIPS-0106` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0106] | Critical | Untested |
| 107 | `UI-TIPS-0107` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0107] | Major | Untested |
| 108 | `UI-TIPS-0108` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0108] | Major | Untested |
| 109 | `UI-TIPS-0109` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0109] | Major | Untested |
| 110 | `UI-TIPS-0110` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0110] | Critical | Untested |
| 111 | `UI-TIPS-0111` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0111] | Critical | Untested |
| 112 | `UI-TIPS-0112` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0112] | Critical | Untested |
| 113 | `UI-TIPS-0113` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0113] | Major | Untested |
| 114 | `UI-TIPS-0114` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0114] | Major | Untested |
| 115 | `UI-TIPS-0115` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0115] | Major | Untested |
| 116 | `UI-TIPS-0116` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0116] | Critical | Untested |
| 117 | `UI-TIPS-0117` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0117] | Critical | Untested |
| 118 | `UI-TIPS-0118` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0118] | Critical | Untested |
| 119 | `UI-TIPS-0119` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0119] | Major | Untested |
| 120 | `UI-TIPS-0120` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0120] | Major | Untested |
| 121 | `UI-TIPS-0121` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0121] | Major | Untested |
| 122 | `UI-TIPS-0122` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0122] | Critical | Untested |
| 123 | `UI-TIPS-0123` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0123] | Critical | Untested |
| 124 | `UI-TIPS-0124` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0124] | Critical | Untested |
| 125 | `UI-TIPS-0125` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0125] | Major | Untested |
| 126 | `UI-TIPS-0126` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0126] | Major | Untested |
| 127 | `UI-TIPS-0127` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0127] | Major | Untested |
| 128 | `UI-TIPS-0128` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0128] | Critical | Untested |
| 129 | `UI-TIPS-0129` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0129] | Critical | Untested |
| 130 | `UI-TIPS-0130` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0130] | Critical | Untested |
| 131 | `UI-TIPS-0131` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0131] | Major | Untested |
| 132 | `UI-TIPS-0132` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0132] | Major | Untested |
| 133 | `UI-TIPS-0133` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0133] | Major | Untested |
| 134 | `UI-TIPS-0134` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0134] | Critical | Untested |
| 135 | `UI-TIPS-0135` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0135] | Critical | Untested |
| 136 | `UI-TIPS-0136` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0136] | Critical | Untested |
| 137 | `UI-TIPS-0137` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0137] | Major | Untested |
| 138 | `UI-TIPS-0138` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0138] | Major | Untested |
| 139 | `UI-TIPS-0139` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0139] | Major | Untested |
| 140 | `UI-TIPS-0140` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0140] | Critical | Untested |
| 141 | `UI-TIPS-0141` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0141] | Critical | Untested |
| 142 | `UI-TIPS-0142` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0142] | Critical | Untested |
| 143 | `UI-TIPS-0143` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0143] | Major | Untested |
| 144 | `UI-TIPS-0144` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0144] | Major | Untested |
| 145 | `UI-TIPS-0145` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0145] | Major | Untested |
| 146 | `UI-TIPS-0146` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0146] | Critical | Untested |
| 147 | `UI-TIPS-0147` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0147] | Critical | Untested |
| 148 | `UI-TIPS-0148` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0148] | Critical | Untested |
| 149 | `UI-TIPS-0149` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0149] | Major | Untested |
| 150 | `UI-TIPS-0150` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0150] | Major | Untested |
| 151 | `UI-TIPS-0151` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0151] | Major | Untested |
| 152 | `UI-TIPS-0152` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0152] | Critical | Untested |
| 153 | `UI-TIPS-0153` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0153] | Critical | Untested |
| 154 | `UI-TIPS-0154` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0154] | Critical | Untested |
| 155 | `UI-TIPS-0155` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0155] | Major | Untested |
| 156 | `UI-TIPS-0156` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0156] | Major | Untested |
| 157 | `UI-TIPS-0157` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0157] | Major | Untested |
| 158 | `UI-TIPS-0158` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0158] | Critical | Untested |
| 159 | `UI-TIPS-0159` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0159] | Critical | Untested |
| 160 | `UI-TIPS-0160` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0160] | Critical | Untested |
| 161 | `UI-TIPS-0161` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0161] | Major | Untested |
| 162 | `UI-TIPS-0162` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0162] | Major | Untested |
| 163 | `UI-TIPS-0163` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0163] | Major | Untested |
| 164 | `UI-TIPS-0164` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0164] | Critical | Untested |
| 165 | `UI-TIPS-0165` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0165] | Critical | Untested |
| 166 | `UI-TIPS-0166` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0166] | Critical | Untested |
| 167 | `UI-TIPS-0167` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0167] | Major | Untested |
| 168 | `UI-TIPS-0168` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0168] | Major | Untested |
| 169 | `UI-TIPS-0169` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0169] | Major | Untested |
| 170 | `UI-TIPS-0170` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0170] | Critical | Untested |
| 171 | `UI-TIPS-0171` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0171] | Critical | Untested |
| 172 | `UI-TIPS-0172` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0172] | Critical | Untested |
| 173 | `UI-TIPS-0173` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0173] | Major | Untested |
| 174 | `UI-TIPS-0174` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0174] | Major | Untested |
| 175 | `UI-TIPS-0175` | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0175] | Major | Untested |
| 176 | `UI-TIPS-0176` | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0176] | Critical | Untested |
| 177 | `UI-TIPS-0177` | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0177] | Critical | Untested |
| 178 | `UI-TIPS-0178` | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0178] | Critical | Untested |
| 179 | `UI-TIPS-0179` | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0179] | Major | Untested |
| 180 | `UI-TIPS-0180` | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0180] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. UI-TIPS-0001 — /tips [Guest] — Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips') [UI-TIPS-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0001 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips') [UI-TIPS-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips').<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; GET /api/tips?page=1&pageSize=12 |
| 8 | **Kết quả mong đợi** | Tab Tips active; gọi tipApi.getAll kèm includePreviews=true và đồng bộ số đếm Recipes trên tab switcher. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 2. UI-TIPS-0002 — /tips [Guest] — Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms [UI-TIPS-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0002 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms [UI-TIPS-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; search='knife' |
| 8 | **Kết quả mong đợi** | Chờ đủ 300ms mới gọi GET /api/tips?search=knife kèm includePreviews=true; hiển thị đúng các thẻ mẹo khớp từ khóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 3. UI-TIPS-0003 — /tips [Guest] — Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController [UI-TIPS-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0003 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController [UI-TIPS-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Request 1 trễ 900ms, Request 4 nhanh 100ms |
| 8 | **Kết quả mong đợi** | Trên phiên Guest, các request trung gian bị abort, kết quả cuối cùng luôn khớp 'knife'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 4. UI-TIPS-0004 — /tips [Guest] — Lọc Access Tier = Free (isFreeOnly=true) trên /tips [UI-TIPS-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0004 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Lọc Access Tier = Free (isFreeOnly=true) trên /tips [UI-TIPS-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Lọc Access Tier = Free (isFreeOnly=true) trên /tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Lọc Access Tier = Free (isFreeOnly=true) trên /tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; tierFilter='free' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=true; Guest chỉ thấy các mẹo miễn phí mở toàn văn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 5. UI-TIPS-0005 — /tips [Guest] — Lọc Access Tier = Members (isFreeOnly=false) trên /tips [UI-TIPS-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0005 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Lọc Access Tier = Members (isFreeOnly=false) trên /tips [UI-TIPS-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Lọc Access Tier = Members (isFreeOnly=false) trên /tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Lọc Access Tier = Members (isFreeOnly=false) trên /tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; tierFilter='members' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=false; Guest thấy danh sách mẹo hội viên gắn nhãn khóa Members/Preview. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 6. UI-TIPS-0006 — /tips [Guest] — Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian) [UI-TIPS-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0006 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian) [UI-TIPS-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian).<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; selectedCategory=1..4 |
| 8 | **Kết quả mong đợi** | Gửi đúng categoryId cho Guest; nhấp lại cùng danh mục để bỏ chọn về null. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 7. UI-TIPS-0007 — /tips [Guest] — Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục [UI-TIPS-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0007 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục [UI-TIPS-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; totalCount=25, page=2 |
| 8 | **Kết quả mong đợi** | Hiển thị bản ghi 13..24 cho Guest không trùng trang 1; scrollIntoView mượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 8. UI-TIPS-0008 — /tips [Guest] — Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên [UI-TIPS-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0008 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên [UI-TIPS-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; totalCount=24, page=2, pageSize=12 |
| 8 | **Kết quả mong đợi** | Nút Next bị disabled trên phiên Guest; không sinh trang 3 rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 9. UI-TIPS-0009 — /tips [Guest] — Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1) [UI-TIPS-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0009 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1) [UI-TIPS-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1).<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; totalCount=1 |
| 8 | **Kết quả mong đợi** | Hiển thị 1 thẻ mẹo duy nhất cho Guest; cả nút Previous và Next đều không khả dụng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 10. UI-TIPS-0010 — /tips [Guest] — Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả [UI-TIPS-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0010 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả [UI-TIPS-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Đang ở page=3 -> lọc còn 2 bản ghi |
| 8 | **Kết quả mong đợi** | Tự đặt lại currentPage=1 và gọi lại trang 1 hợp lệ cho Guest. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 11. UI-TIPS-0011 — /tips [Guest] — API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc [UI-TIPS-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0011 |
| 3 | **Tên kiểm thử** | /tips [Guest] — API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc [UI-TIPS-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; GET /api/tips -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị EmptyState rõ ràng cho Guest; bấm Reset khôi phục danh sách gốc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 12. UI-TIPS-0012 — /tips [Guest] — API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi [UI-TIPS-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0012 |
| 3 | **Tên kiểm thử** | /tips [Guest] — API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi [UI-TIPS-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Lần 1: 503 -> click Retry -> Lần 2: 200 |
| 8 | **Kết quả mong đợi** | Tắt skeleton, hiện thông báo lỗi cho Guest; bấm Retry tăng retryKey tải lại thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 13. UI-TIPS-0013 — /tips [Guest] — Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới [UI-TIPS-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0013 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới [UI-TIPS-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; GET /api/tips trễ 1000ms |
| 8 | **Kết quả mong đợi** | Hiển thị skeleton ổn định trên phiên Guest, không nhấp nháy EmptyState giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 14. UI-TIPS-0014 — /tips [Guest] — Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount } [UI-TIPS-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0014 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount } [UI-TIPS-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount }.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Array vs PagedResult |
| 8 | **Kết quả mong đợi** | Cả hai cấu trúc JSON đều được parse và tính tổng trang chính xác cho Guest. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 15. UI-TIPS-0015 — /tips [Guest] — Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>') [UI-TIPS-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0015 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>') [UI-TIPS-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>').<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Unicode + XSS query |
| 8 | **Kết quả mong đợi** | Encode query an toàn trên phiên Guest; không thực thi script trong ô tìm kiếm hay EmptyState. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 16. UI-TIPS-0016 — /tips [Guest] — Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips [UI-TIPS-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0016 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips [UI-TIPS-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Browser reload tại /tips |
| 8 | **Kết quả mong đợi** | Sau F5, phiên Guest hydrate lại đúng trạng thái và giữ initialTab='tips'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 17. UI-TIPS-0017 — /tips [Guest] — Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips [UI-TIPS-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0017 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips [UI-TIPS-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; activeTab: tips -> recipes -> tips |
| 8 | **Kết quả mong đợi** | Dữ liệu của Guest chuyển đổi sạch giữa tipApi và recipeApi không trộn lẫn bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 18. UI-TIPS-0018 — /tips [Guest] — Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar [UI-TIPS-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0018 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar [UI-TIPS-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Đang ở /recipes -> click Navbar 'Tips' |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA trên phiên Guest: kiểm chứng đồng bộ activeTab khi prop initialTab đổi từ 'recipes' sang 'tips'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 19. UI-TIPS-0019 — /tips [Guest] — Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true) [UI-TIPS-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0019 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true) [UI-TIPS-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true).<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Click thẻ Tip Free |
| 8 | **Kết quả mong đợi** | Modal mở ra hiển thị 100% nội dung mẹo cho Guest và không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 20. UI-TIPS-0020 — /tips [Guest] — Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò [UI-TIPS-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0020 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò [UI-TIPS-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Click thẻ Tip Paid (6 câu chuyên sâu) |
| 8 | **Kết quả mong đợi** | Guest không có gói Active: modal chỉ hiển thị 30% nội dung (splitHalfText) + đoạn teaser mờ + PreviewGateCard khóa nội dung. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 21. UI-TIPS-0021 — /tips [Guest] — Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape [UI-TIPS-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0021 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape [UI-TIPS-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Mở Tip modal -> nhấn Escape |
| 8 | **Kết quả mong đợi** | Modal đóng gọn trên phiên Guest và trả focus về thẻ mẹo vừa mở. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 22. UI-TIPS-0022 — /tips [Guest] — Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal [UI-TIPS-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0022 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal [UI-TIPS-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; isFree=false; 12 từ không dấu câu |
| 8 | **Kết quả mong đợi** | Chế độ preview của Guest cắt theo ngưỡng 30% ký tự tại ranh giới từ và gắn hậu tố '...'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 23. UI-TIPS-0023 — /tips [Guest] — Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching') [UI-TIPS-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0023 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching') [UI-TIPS-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching').<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; content='Blanching' |
| 8 | **Kết quả mong đợi** | Không văng lỗi trên phiên Guest; hiển thị từ 'Blanching' sạch không gắn '...' thừa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 24. UI-TIPS-0024 — /tips [Guest] — Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)> [UI-TIPS-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0024 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)> [UI-TIPS-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)>. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)>.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; content chứa payload HTML/script |
| 8 | **Kết quả mong đợi** | Modal trên phiên Guest hiển thị văn bản thuần đã escape, không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 25. UI-TIPS-0025 — /tips [Guest] — Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl [UI-TIPS-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0025 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl [UI-TIPS-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; imageUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | getSafeHttpsUrl trả null -> hiển thị ảnh fallback Atelier an toàn cho Guest. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 26. UI-TIPS-0026 — /tips [Guest] — Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí [UI-TIPS-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0026 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí [UI-TIPS-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Mở modal Tip Paid (isFree=false) |
| 8 | **Kết quả mong đợi** | Guest bấm CTA chuyển sang /register hoặc /login kèm state.from='/tips'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 27. UI-TIPS-0027 — /tips [Guest] — Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi [UI-TIPS-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0027 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi [UI-TIPS-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; useEffect dependency isAuthenticated |
| 8 | **Kết quả mong đợi** | Khi trạng thái đăng nhập của Guest thay đổi, useEffect tự gọi lại tipApi với bộ tham số quyền mới nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 28. UI-TIPS-0028 — /tips [Guest] — Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính [UI-TIPS-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0028 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính [UI-TIPS-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; tipApi 200; recipeApi background 500 |
| 8 | **Kết quả mong đợi** | Khối .catch(() => {}) nuốt lỗi đếm nền; Guest vẫn duyệt danh sách Tips bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 29. UI-TIPS-0029 — /tips [Guest] — Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px [UI-TIPS-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0029 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px [UI-TIPS-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Trên phiên Guest, lưới thẻ tự đổi 1/2/3 cột và nội dung modal cuộn mượt trong màn hình nhỏ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 30. UI-TIPS-0030 — /tips [Guest] — Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím [UI-TIPS-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0030 |
| 3 | **Tên kiểm thử** | /tips [Guest] — Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím [UI-TIPS-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Guest: Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Guest (isAuthenticated=False).<br>2. Thực hiện kịch bản: Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Guest; isAuthenticated=False; Tab / Shift+Tab / Enter / Escape |
| 8 | **Kết quả mong đợi** | Mọi điều khiển trên /tips của Guest đều có vòng focus rõ và vận hành không cần chuột. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 31. UI-TIPS-0031 — /tips [Member active] — Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips') [UI-TIPS-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0031 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips') [UI-TIPS-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips').<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; GET /api/tips?page=1&pageSize=12 |
| 8 | **Kết quả mong đợi** | Tab Tips active; gọi tipApi.getAll kèm Bearer JWT (không gửi includePreviews) và đồng bộ số đếm Recipes trên tab switcher. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 32. UI-TIPS-0032 — /tips [Member active] — Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms [UI-TIPS-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0032 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms [UI-TIPS-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; search='knife' |
| 8 | **Kết quả mong đợi** | Chờ đủ 300ms mới gọi GET /api/tips?search=knife kèm Bearer JWT (không gửi includePreviews); hiển thị đúng các thẻ mẹo khớp từ khóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 33. UI-TIPS-0033 — /tips [Member active] — Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController [UI-TIPS-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0033 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController [UI-TIPS-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Request 1 trễ 900ms, Request 4 nhanh 100ms |
| 8 | **Kết quả mong đợi** | Trên phiên Member active, các request trung gian bị abort, kết quả cuối cùng luôn khớp 'knife'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 34. UI-TIPS-0034 — /tips [Member active] — Lọc Access Tier = Free (isFreeOnly=true) trên /tips [UI-TIPS-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0034 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Lọc Access Tier = Free (isFreeOnly=true) trên /tips [UI-TIPS-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Lọc Access Tier = Free (isFreeOnly=true) trên /tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Lọc Access Tier = Free (isFreeOnly=true) trên /tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; tierFilter='free' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=true; Member active chỉ thấy các mẹo miễn phí mở toàn văn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 35. UI-TIPS-0035 — /tips [Member active] — Lọc Access Tier = Members (isFreeOnly=false) trên /tips [UI-TIPS-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0035 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Lọc Access Tier = Members (isFreeOnly=false) trên /tips [UI-TIPS-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Lọc Access Tier = Members (isFreeOnly=false) trên /tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Lọc Access Tier = Members (isFreeOnly=false) trên /tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; tierFilter='members' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=false; Member active thấy danh sách mẹo hội viên mở khóa đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 36. UI-TIPS-0036 — /tips [Member active] — Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian) [UI-TIPS-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0036 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian) [UI-TIPS-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian).<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; selectedCategory=1..4 |
| 8 | **Kết quả mong đợi** | Gửi đúng categoryId cho Member active; nhấp lại cùng danh mục để bỏ chọn về null. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 37. UI-TIPS-0037 — /tips [Member active] — Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục [UI-TIPS-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0037 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục [UI-TIPS-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; totalCount=25, page=2 |
| 8 | **Kết quả mong đợi** | Hiển thị bản ghi 13..24 cho Member active không trùng trang 1; scrollIntoView mượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 38. UI-TIPS-0038 — /tips [Member active] — Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên [UI-TIPS-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0038 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên [UI-TIPS-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; totalCount=24, page=2, pageSize=12 |
| 8 | **Kết quả mong đợi** | Nút Next bị disabled trên phiên Member active; không sinh trang 3 rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 39. UI-TIPS-0039 — /tips [Member active] — Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1) [UI-TIPS-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0039 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1) [UI-TIPS-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1).<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; totalCount=1 |
| 8 | **Kết quả mong đợi** | Hiển thị 1 thẻ mẹo duy nhất cho Member active; cả nút Previous và Next đều không khả dụng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 40. UI-TIPS-0040 — /tips [Member active] — Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả [UI-TIPS-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0040 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả [UI-TIPS-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Đang ở page=3 -> lọc còn 2 bản ghi |
| 8 | **Kết quả mong đợi** | Tự đặt lại currentPage=1 và gọi lại trang 1 hợp lệ cho Member active. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 41. UI-TIPS-0041 — /tips [Member active] — API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc [UI-TIPS-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0041 |
| 3 | **Tên kiểm thử** | /tips [Member active] — API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc [UI-TIPS-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; GET /api/tips -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị EmptyState rõ ràng cho Member active; bấm Reset khôi phục danh sách gốc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 42. UI-TIPS-0042 — /tips [Member active] — API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi [UI-TIPS-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0042 |
| 3 | **Tên kiểm thử** | /tips [Member active] — API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi [UI-TIPS-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Lần 1: 503 -> click Retry -> Lần 2: 200 |
| 8 | **Kết quả mong đợi** | Tắt skeleton, hiện thông báo lỗi cho Member active; bấm Retry tăng retryKey tải lại thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 43. UI-TIPS-0043 — /tips [Member active] — Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới [UI-TIPS-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0043 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới [UI-TIPS-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; GET /api/tips trễ 1000ms |
| 8 | **Kết quả mong đợi** | Hiển thị skeleton ổn định trên phiên Member active, không nhấp nháy EmptyState giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 44. UI-TIPS-0044 — /tips [Member active] — Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount } [UI-TIPS-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0044 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount } [UI-TIPS-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount }.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Array vs PagedResult |
| 8 | **Kết quả mong đợi** | Cả hai cấu trúc JSON đều được parse và tính tổng trang chính xác cho Member active. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 45. UI-TIPS-0045 — /tips [Member active] — Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>') [UI-TIPS-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0045 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>') [UI-TIPS-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>').<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Unicode + XSS query |
| 8 | **Kết quả mong đợi** | Encode query an toàn trên phiên Member active; không thực thi script trong ô tìm kiếm hay EmptyState. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 46. UI-TIPS-0046 — /tips [Member active] — Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips [UI-TIPS-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0046 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips [UI-TIPS-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Browser reload tại /tips |
| 8 | **Kết quả mong đợi** | Sau F5, phiên Member active hydrate lại đúng trạng thái và giữ initialTab='tips'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 47. UI-TIPS-0047 — /tips [Member active] — Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips [UI-TIPS-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0047 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips [UI-TIPS-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; activeTab: tips -> recipes -> tips |
| 8 | **Kết quả mong đợi** | Dữ liệu của Member active chuyển đổi sạch giữa tipApi và recipeApi không trộn lẫn bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 48. UI-TIPS-0048 — /tips [Member active] — Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar [UI-TIPS-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0048 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar [UI-TIPS-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Đang ở /recipes -> click Navbar 'Tips' |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA trên phiên Member active: kiểm chứng đồng bộ activeTab khi prop initialTab đổi từ 'recipes' sang 'tips'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 49. UI-TIPS-0049 — /tips [Member active] — Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true) [UI-TIPS-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0049 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true) [UI-TIPS-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true).<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Click thẻ Tip Free |
| 8 | **Kết quả mong đợi** | Modal mở ra hiển thị 100% nội dung mẹo cho Member active và không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 50. UI-TIPS-0050 — /tips [Member active] — Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò [UI-TIPS-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0050 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò [UI-TIPS-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Click thẻ Tip Paid (6 câu chuyên sâu) |
| 8 | **Kết quả mong đợi** | Member active có quyền FULL: modal hiển thị trọn vẹn 100% cả 6 câu bí quyết, không bị làm mờ và không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 51. UI-TIPS-0051 — /tips [Member active] — Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape [UI-TIPS-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0051 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape [UI-TIPS-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Mở Tip modal -> nhấn Escape |
| 8 | **Kết quả mong đợi** | Modal đóng gọn trên phiên Member active và trả focus về thẻ mẹo vừa mở. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 52. UI-TIPS-0052 — /tips [Member active] — Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal [UI-TIPS-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0052 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal [UI-TIPS-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; isFree=false; 12 từ không dấu câu |
| 8 | **Kết quả mong đợi** | Member active thấy nguyên vẹn câu 12 từ không bị cắt hay gắn '...'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 53. UI-TIPS-0053 — /tips [Member active] — Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching') [UI-TIPS-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0053 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching') [UI-TIPS-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching').<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; content='Blanching' |
| 8 | **Kết quả mong đợi** | Không văng lỗi trên phiên Member active; hiển thị từ 'Blanching' sạch không gắn '...' thừa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 54. UI-TIPS-0054 — /tips [Member active] — Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)> [UI-TIPS-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0054 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)> [UI-TIPS-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)>. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)>.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; content chứa payload HTML/script |
| 8 | **Kết quả mong đợi** | Modal trên phiên Member active hiển thị văn bản thuần đã escape, không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 55. UI-TIPS-0055 — /tips [Member active] — Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl [UI-TIPS-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0055 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl [UI-TIPS-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; imageUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | getSafeHttpsUrl trả null -> hiển thị ảnh fallback Atelier an toàn cho Member active. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 56. UI-TIPS-0056 — /tips [Member active] — Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí [UI-TIPS-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0056 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí [UI-TIPS-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Mở modal Tip Paid (isFree=false) |
| 8 | **Kết quả mong đợi** | Member active đã mở khóa 100% nên khối CTA PreviewGateCard không xuất hiện trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 57. UI-TIPS-0057 — /tips [Member active] — Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi [UI-TIPS-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0057 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi [UI-TIPS-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; useEffect dependency isAuthenticated |
| 8 | **Kết quả mong đợi** | Khi trạng thái đăng nhập của Member active thay đổi, useEffect tự gọi lại tipApi với bộ tham số quyền mới nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 58. UI-TIPS-0058 — /tips [Member active] — Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính [UI-TIPS-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0058 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính [UI-TIPS-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; tipApi 200; recipeApi background 500 |
| 8 | **Kết quả mong đợi** | Khối .catch(() => {}) nuốt lỗi đếm nền; Member active vẫn duyệt danh sách Tips bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 59. UI-TIPS-0059 — /tips [Member active] — Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px [UI-TIPS-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0059 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px [UI-TIPS-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Trên phiên Member active, lưới thẻ tự đổi 1/2/3 cột và nội dung modal cuộn mượt trong màn hình nhỏ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 60. UI-TIPS-0060 — /tips [Member active] — Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím [UI-TIPS-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0060 |
| 3 | **Tên kiểm thử** | /tips [Member active] — Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím [UI-TIPS-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member active: Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member active (isAuthenticated=True).<br>2. Thực hiện kịch bản: Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member active; isAuthenticated=True; Tab / Shift+Tab / Enter / Escape |
| 8 | **Kết quả mong đợi** | Mọi điều khiển trên /tips của Member active đều có vòng focus rõ và vận hành không cần chuột. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 61. UI-TIPS-0061 — /tips [Member expired] — Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips') [UI-TIPS-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0061 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips') [UI-TIPS-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tải mặc định trang /tips mở đúng tab Cooking Tips (initialTab='tips').<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; GET /api/tips?page=1&pageSize=12 |
| 8 | **Kết quả mong đợi** | Tab Tips active; gọi tipApi.getAll kèm Bearer JWT (không gửi includePreviews) và đồng bộ số đếm Recipes trên tab switcher. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 62. UI-TIPS-0062 — /tips [Member expired] — Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms [UI-TIPS-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0062 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms [UI-TIPS-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tìm kiếm mẹo với từ khóa 'knife' qua debounce 300ms.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; search='knife' |
| 8 | **Kết quả mong đợi** | Chờ đủ 300ms mới gọi GET /api/tips?search=knife kèm Bearer JWT (không gửi includePreviews); hiển thị đúng các thẻ mẹo khớp từ khóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 63. UI-TIPS-0063 — /tips [Member expired] — Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController [UI-TIPS-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0063 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController [UI-TIPS-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Gõ nhanh liên tiếp ('k'->'kn'->'kni'->'knife') hủy request cũ bằng AbortController.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Request 1 trễ 900ms, Request 4 nhanh 100ms |
| 8 | **Kết quả mong đợi** | Trên phiên Member expired, các request trung gian bị abort, kết quả cuối cùng luôn khớp 'knife'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 64. UI-TIPS-0064 — /tips [Member expired] — Lọc Access Tier = Free (isFreeOnly=true) trên /tips [UI-TIPS-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0064 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Lọc Access Tier = Free (isFreeOnly=true) trên /tips [UI-TIPS-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Lọc Access Tier = Free (isFreeOnly=true) trên /tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Lọc Access Tier = Free (isFreeOnly=true) trên /tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; tierFilter='free' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=true; Member expired chỉ thấy các mẹo miễn phí mở toàn văn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 65. UI-TIPS-0065 — /tips [Member expired] — Lọc Access Tier = Members (isFreeOnly=false) trên /tips [UI-TIPS-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0065 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Lọc Access Tier = Members (isFreeOnly=false) trên /tips [UI-TIPS-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Lọc Access Tier = Members (isFreeOnly=false) trên /tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Lọc Access Tier = Members (isFreeOnly=false) trên /tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; tierFilter='members' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=false; Member expired thấy danh sách mẹo hội viên gắn nhãn khóa Members/Preview. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 66. UI-TIPS-0066 — /tips [Member expired] — Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian) [UI-TIPS-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0066 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian) [UI-TIPS-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Lọc theo 4 danh mục trực quan (Juices, Vegetarian, Prime Cuts, Italian).<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; selectedCategory=1..4 |
| 8 | **Kết quả mong đợi** | Gửi đúng categoryId cho Member expired; nhấp lại cùng danh mục để bỏ chọn về null. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 67. UI-TIPS-0067 — /tips [Member expired] — Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục [UI-TIPS-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0067 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục [UI-TIPS-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Phân trang sang trang 2 (page=2, pageSize=12) và cuộn mượt lên đầu danh mục.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; totalCount=25, page=2 |
| 8 | **Kết quả mong đợi** | Hiển thị bản ghi 13..24 cho Member expired không trùng trang 1; scrollIntoView mượt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 68. UI-TIPS-0068 — /tips [Member expired] — Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên [UI-TIPS-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0068 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên [UI-TIPS-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Trang cuối cùng: vô hiệu hóa nút Next chống vượt biên.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; totalCount=24, page=2, pageSize=12 |
| 8 | **Kết quả mong đợi** | Nút Next bị disabled trên phiên Member expired; không sinh trang 3 rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 69. UI-TIPS-0069 — /tips [Member expired] — Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1) [UI-TIPS-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0069 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1) [UI-TIPS-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Biên phân trang chỉ có đúng 1 bản ghi (totalCount=1).<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; totalCount=1 |
| 8 | **Kết quả mong đợi** | Hiển thị 1 thẻ mẹo duy nhất cho Member expired; cả nút Previous và Next đều không khả dụng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 70. UI-TIPS-0070 — /tips [Member expired] — Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả [UI-TIPS-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0070 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả [UI-TIPS-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tự động kẹp currentPage về maxPage khi bộ lọc thu hẹp kết quả.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Đang ở page=3 -> lọc còn 2 bản ghi |
| 8 | **Kết quả mong đợi** | Tự đặt lại currentPage=1 và gọi lại trang 1 hợp lệ cho Member expired. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 71. UI-TIPS-0071 — /tips [Member expired] — API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc [UI-TIPS-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0071 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc [UI-TIPS-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: API trả danh sách rỗng [] -> hiển thị EmptyState kèm nút xóa bộ lọc.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; GET /api/tips -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị EmptyState rõ ràng cho Member expired; bấm Reset khôi phục danh sách gốc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 72. UI-TIPS-0072 — /tips [Member expired] — API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi [UI-TIPS-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0072 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi [UI-TIPS-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: API GET /api/tips lỗi HTTP 503 -> hiển thị lỗi và nút Retry phục hồi.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Lần 1: 503 -> click Retry -> Lần 2: 200 |
| 8 | **Kết quả mong đợi** | Tắt skeleton, hiện thông báo lỗi cho Member expired; bấm Retry tăng retryKey tải lại thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 73. UI-TIPS-0073 — /tips [Member expired] — Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới [UI-TIPS-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0073 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới [UI-TIPS-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Trạng thái đang tải hiển thị CulinarySkeleton đúng bố cục lưới.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; GET /api/tips trễ 1000ms |
| 8 | **Kết quả mong đợi** | Hiển thị skeleton ổn định trên phiên Member expired, không nhấp nháy EmptyState giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 74. UI-TIPS-0074 — /tips [Member expired] — Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount } [UI-TIPS-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0074 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount } [UI-TIPS-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tương thích cả 2 dạng payload: mảng phẳng [] và PagedResult { items, totalCount }.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Array vs PagedResult |
| 8 | **Kết quả mong đợi** | Cả hai cấu trúc JSON đều được parse và tính tổng trang chính xác cho Member expired. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 75. UI-TIPS-0075 — /tips [Member expired] — Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>') [UI-TIPS-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0075 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>') [UI-TIPS-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tìm kiếm chuỗi Unicode tiếng Việt & XSS sentinel ('mẹo hầm xương <script>alert(1)</script>').<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Unicode + XSS query |
| 8 | **Kết quả mong đợi** | Encode query an toàn trên phiên Member expired; không thực thi script trong ô tìm kiếm hay EmptyState. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 76. UI-TIPS-0076 — /tips [Member expired] — Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips [UI-TIPS-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0076 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips [UI-TIPS-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tải lại trang (F5) tại đường dẫn /tips giữ nguyên tab Cooking Tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Browser reload tại /tips |
| 8 | **Kết quả mong đợi** | Sau F5, phiên Member expired hydrate lại đúng trạng thái và giữ initialTab='tips'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 77. UI-TIPS-0077 — /tips [Member expired] — Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips [UI-TIPS-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0077 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips [UI-TIPS-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Chuyển qua lại tab Tips <-> Recipes ngay trên trang /tips.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; activeTab: tips -> recipes -> tips |
| 8 | **Kết quả mong đợi** | Dữ liệu của Member expired chuyển đổi sạch giữa tipApi và recipeApi không trộn lẫn bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 78. UI-TIPS-0078 — /tips [Member expired] — Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar [UI-TIPS-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0078 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar [UI-TIPS-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Kiểm toán điều hướng SPA từ /recipes sang /tips bằng liên kết trên Navbar.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Đang ở /recipes -> click Navbar 'Tips' |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA trên phiên Member expired: kiểm chứng đồng bộ activeTab khi prop initialTab đổi từ 'recipes' sang 'tips'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 79. UI-TIPS-0079 — /tips [Member expired] — Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true) [UI-TIPS-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0079 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true) [UI-TIPS-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Mở modal đọc chi tiết Mẹo Miễn phí (isFree=true).<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Click thẻ Tip Free |
| 8 | **Kết quả mong đợi** | Modal mở ra hiển thị 100% nội dung mẹo cho Member expired và không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 80. UI-TIPS-0080 — /tips [Member expired] — Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò [UI-TIPS-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0080 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò [UI-TIPS-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Mở modal đọc chi tiết Mẹo Trả phí (isFree=false) theo quyền của vai trò.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Click thẻ Tip Paid (6 câu chuyên sâu) |
| 8 | **Kết quả mong đợi** | Member expired không có gói Active: modal chỉ hiển thị 30% nội dung (splitHalfText) + đoạn teaser mờ + PreviewGateCard khóa nội dung. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 81. UI-TIPS-0081 — /tips [Member expired] — Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape [UI-TIPS-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0081 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape [UI-TIPS-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Đóng modal chi tiết mẹo bằng nút Close hoặc phím Escape.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Mở Tip modal -> nhấn Escape |
| 8 | **Kết quả mong đợi** | Modal đóng gọn trên phiên Member expired và trả focus về thẻ mẹo vừa mở. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 82. UI-TIPS-0082 — /tips [Member expired] — Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal [UI-TIPS-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0082 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal [UI-TIPS-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Xử lý mẹo Paid gồm 1 câu dài 12 từ không dấu chấm câu trong modal.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; isFree=false; 12 từ không dấu câu |
| 8 | **Kết quả mong đợi** | Chế độ preview của Member expired cắt theo ngưỡng 30% ký tự tại ranh giới từ và gắn hậu tố '...'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 83. UI-TIPS-0083 — /tips [Member expired] — Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching') [UI-TIPS-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0083 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching') [UI-TIPS-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Xử lý biên mẹo chỉ có đúng 1 từ duy nhất ('Blanching').<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; content='Blanching' |
| 8 | **Kết quả mong đợi** | Không văng lỗi trên phiên Member expired; hiển thị từ 'Blanching' sạch không gắn '...' thừa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 84. UI-TIPS-0084 — /tips [Member expired] — Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)> [UI-TIPS-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0084 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)> [UI-TIPS-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)>. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Chống XSS khi nội dung mẹo chứa thẻ <img src=x onerror=alert(1)>.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; content chứa payload HTML/script |
| 8 | **Kết quả mong đợi** | Modal trên phiên Member expired hiển thị văn bản thuần đã escape, không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 85. UI-TIPS-0085 — /tips [Member expired] — Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl [UI-TIPS-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0085 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl [UI-TIPS-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Chặn URL ảnh minh họa mẹo không an toàn (http:// hoặc javascript:) qua getSafeHttpsUrl.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; imageUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | getSafeHttpsUrl trả null -> hiển thị ảnh fallback Atelier an toàn cho Member expired. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 86. UI-TIPS-0086 — /tips [Member expired] — Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí [UI-TIPS-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0086 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí [UI-TIPS-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Hành vi khu vực CTA nâng cấp / gia hạn bên trong modal Mẹo Trả phí.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Mở modal Tip Paid (isFree=false) |
| 8 | **Kết quả mong đợi** | Member expired thấy thông báo khóa hội viên và điều hướng tới /profile để gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 87. UI-TIPS-0087 — /tips [Member expired] — Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi [UI-TIPS-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0087 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi [UI-TIPS-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Tự động tải lại danh sách /tips khi trạng thái isAuthenticated thay đổi.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; useEffect dependency isAuthenticated |
| 8 | **Kết quả mong đợi** | Khi trạng thái đăng nhập của Member expired thay đổi, useEffect tự gọi lại tipApi với bộ tham số quyền mới nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 88. UI-TIPS-0088 — /tips [Member expired] — Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính [UI-TIPS-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0088 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính [UI-TIPS-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Lỗi API đếm số lượng Recipes chạy nền không làm ảnh hưởng danh sách Tips chính.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; tipApi 200; recipeApi background 500 |
| 8 | **Kết quả mong đợi** | Khối .catch(() => {}) nuốt lỗi đếm nền; Member expired vẫn duyệt danh sách Tips bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 89. UI-TIPS-0089 — /tips [Member expired] — Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px [UI-TIPS-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0089 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px [UI-TIPS-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Hiển thị lưới thẻ và modal Tips thích ứng ở 360px / 768px / 1280px.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Viewport 360x800, 768x1024, 1280x800 |
| 8 | **Kết quả mong đợi** | Trên phiên Member expired, lưới thẻ tự đổi 1/2/3 cột và nội dung modal cuộn mượt trong màn hình nhỏ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 90. UI-TIPS-0090 — /tips [Member expired] — Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím [UI-TIPS-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0090 |
| 3 | **Tên kiểm thử** | /tips [Member expired] — Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím [UI-TIPS-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang mẹo nấu ăn (/tips) với vai trò Member expired: Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /tips với phiên Member expired (isAuthenticated=True).<br>2. Thực hiện kịch bản: Điều hướng trọn vẹn bộ lọc, phân trang và modal mẹo chỉ bằng bàn phím.<br>3. Kiểm tra request API, danh sách thẻ và modal chi tiết. |
| 7 | **Dữ liệu để kiểm thử** | route='/tips'; actor=Member expired; isAuthenticated=True; Tab / Shift+Tab / Enter / Escape |
| 8 | **Kết quả mong đợi** | Mọi điều khiển trên /tips của Member expired đều có vòng focus rõ và vận hành không cần chuột. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 91. UI-TIPS-0091 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0091 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Reset bộ lọc khi đang bật đồng thời Search + Category + Tier. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Reset bộ lọc khi đang bật đồng thời Search + Category + Tier (search='salt', categoryId=2, tierFilter='free').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | search='salt', categoryId=2, tierFilter='free'; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 92. UI-TIPS-0092 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0092 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Reset bộ lọc khi đang bật đồng thời Search + Category + Tier. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Reset bộ lọc khi đang bật đồng thời Search + Category + Tier (search='salt', categoryId=2, tierFilter='free').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | search='salt', categoryId=2, tierFilter='free'; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 93. UI-TIPS-0093 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0093 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Reset bộ lọc khi đang bật đồng thời Search + Category + Tier. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Reset bộ lọc khi đang bật đồng thời Search + Category + Tier (search='salt', categoryId=2, tierFilter='free').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | search='salt', categoryId=2, tierFilter='free'; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 94. UI-TIPS-0094 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0094 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Reset bộ lọc khi đang bật đồng thời Search + Category + Tier. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Reset bộ lọc khi đang bật đồng thời Search + Category + Tier (search='salt', categoryId=2, tierFilter='free').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | search='salt', categoryId=2, tierFilter='free'; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 95. UI-TIPS-0095 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0095 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Reset bộ lọc khi đang bật đồng thời Search + Category + Tier. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Reset bộ lọc khi đang bật đồng thời Search + Category + Tier (search='salt', categoryId=2, tierFilter='free').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | search='salt', categoryId=2, tierFilter='free'; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 96. UI-TIPS-0096 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0096 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Reset bộ lọc khi đang bật đồng thời Search + Category + Tier [UI-TIPS-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Reset bộ lọc khi đang bật đồng thời Search + Category + Tier. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Reset bộ lọc khi đang bật đồng thời Search + Category + Tier (search='salt', categoryId=2, tierFilter='free').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | search='salt', categoryId=2, tierFilter='free'; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 97. UI-TIPS-0097 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0097 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All (Rapid tierFilter switching).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Rapid tierFilter switching; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 98. UI-TIPS-0098 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0098 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All (Rapid tierFilter switching).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Rapid tierFilter switching; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 99. UI-TIPS-0099 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0099 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All (Rapid tierFilter switching).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Rapid tierFilter switching; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 100. UI-TIPS-0100 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0100 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All (Rapid tierFilter switching).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Rapid tierFilter switching; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 101. UI-TIPS-0101 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0101 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All (Rapid tierFilter switching).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Rapid tierFilter switching; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 102. UI-TIPS-0102 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0102 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All [UI-TIPS-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Chuyển đổi liên tiếp giữa 3 tầng All -> Free -> Members -> All (Rapid tierFilter switching).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Rapid tierFilter switching; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 103. UI-TIPS-0103 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0103 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') (searchTerm='     ').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | searchTerm='     '; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 104. UI-TIPS-0104 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0104 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') (searchTerm='     ').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | searchTerm='     '; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 105. UI-TIPS-0105 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0105 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') (searchTerm='     ').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | searchTerm='     '; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 106. UI-TIPS-0106 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0106 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') (searchTerm='     ').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | searchTerm='     '; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 107. UI-TIPS-0107 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0107 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') (searchTerm='     ').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | searchTerm='     '; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 108. UI-TIPS-0108 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0108 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') [UI-TIPS-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Gõ chuỗi tìm kiếm chỉ gồm khoảng trắng ('     ') (searchTerm='     ').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | searchTerm='     '; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 109. UI-TIPS-0109 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0109 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách (title length=250 chars).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | title length=250 chars; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 110. UI-TIPS-0110 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0110 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách (title length=250 chars).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | title length=250 chars; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 111. UI-TIPS-0111 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0111 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách (title length=250 chars).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | title length=250 chars; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 112. UI-TIPS-0112 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0112 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách (title length=250 chars).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | title length=250 chars; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 113. UI-TIPS-0113 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0113 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách (title length=250 chars).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | title length=250 chars; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 114. UI-TIPS-0114 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0114 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách [UI-TIPS-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Tiêu đề mẹo dài 250 ký tự Unicode trên thẻ danh sách (title length=250 chars).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | title length=250 chars; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 115. UI-TIPS-0115 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0115 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' (content with \r\n and •).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | content with \r\n and •; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 116. UI-TIPS-0116 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0116 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' (content with \r\n and •).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | content with \r\n and •; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 117. UI-TIPS-0117 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0117 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' (content with \r\n and •).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | content with \r\n and •; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 118. UI-TIPS-0118 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0118 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' (content with \r\n and •).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | content with \r\n and •; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 119. UI-TIPS-0119 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0119 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' (content with \r\n and •).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | content with \r\n and •; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 120. UI-TIPS-0120 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0120 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' [UI-TIPS-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Nội dung mẹo pha trộn xuống dòng CRLF và ký tự bullet '•' (content with \r\n and •).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | content with \r\n and •; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 121. UI-TIPS-0121 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0121 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) (authorName='Chef James Thew').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | authorName='Chef James Thew'; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 122. UI-TIPS-0122 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0122 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) (authorName='Chef James Thew').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | authorName='Chef James Thew'; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 123. UI-TIPS-0123 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0123 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) (authorName='Chef James Thew').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | authorName='Chef James Thew'; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 124. UI-TIPS-0124 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0124 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) (authorName='Chef James Thew').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | authorName='Chef James Thew'; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 125. UI-TIPS-0125 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0125 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) (authorName='Chef James Thew').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | authorName='Chef James Thew'; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 126. UI-TIPS-0126 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0126 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) [UI-TIPS-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Hiển thị tên tác giả và huy hiệu quyền truy cập (Free vs Members) (authorName='Chef James Thew').<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | authorName='Chef James Thew'; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 127. UI-TIPS-0127 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0127 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng (Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 128. UI-TIPS-0128 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0128 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng (Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 129. UI-TIPS-0129 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0129 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng (Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 130. UI-TIPS-0130 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0130 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng (Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 131. UI-TIPS-0131 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0131 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng (Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 132. UI-TIPS-0132 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0132 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng [UI-TIPS-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Phục hồi bằng nút Retry sau khi request đầu tiên bị timeout mạng (Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Attempt 1 timeout -> Click Retry -> Attempt 2 200 OK; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 133. UI-TIPS-0133 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0133 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau (selectedTip: TipA -> null -> TipB).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | selectedTip: TipA -> null -> TipB; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 134. UI-TIPS-0134 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0134 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau (selectedTip: TipA -> null -> TipB).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | selectedTip: TipA -> null -> TipB; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 135. UI-TIPS-0135 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0135 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau (selectedTip: TipA -> null -> TipB).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | selectedTip: TipA -> null -> TipB; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 136. UI-TIPS-0136 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0136 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau (selectedTip: TipA -> null -> TipB).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | selectedTip: TipA -> null -> TipB; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 137. UI-TIPS-0137 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0137 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau (selectedTip: TipA -> null -> TipB).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | selectedTip: TipA -> null -> TipB; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 138. UI-TIPS-0138 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0138 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau [UI-TIPS-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Mở liên tiếp Tip A rồi đóng và mở Tip B có độ dài/quyền khác nhau (selectedTip: TipA -> null -> TipB).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | selectedTip: TipA -> null -> TipB; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 139. UI-TIPS-0139 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0139 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Xử lý biên phân trang khi API trả totalCount=0 và items=[]. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Xử lý biên phân trang khi API trả totalCount=0 và items=[] (totalCount=0, items=[]).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=0, items=[]; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 140. UI-TIPS-0140 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0140 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Xử lý biên phân trang khi API trả totalCount=0 và items=[]. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Xử lý biên phân trang khi API trả totalCount=0 và items=[] (totalCount=0, items=[]).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=0, items=[]; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 141. UI-TIPS-0141 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0141 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Xử lý biên phân trang khi API trả totalCount=0 và items=[]. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Xử lý biên phân trang khi API trả totalCount=0 và items=[] (totalCount=0, items=[]).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=0, items=[]; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 142. UI-TIPS-0142 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0142 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Xử lý biên phân trang khi API trả totalCount=0 và items=[]. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Xử lý biên phân trang khi API trả totalCount=0 và items=[] (totalCount=0, items=[]).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=0, items=[]; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 143. UI-TIPS-0143 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0143 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Xử lý biên phân trang khi API trả totalCount=0 và items=[]. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Xử lý biên phân trang khi API trả totalCount=0 và items=[] (totalCount=0, items=[]).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=0, items=[]; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 144. UI-TIPS-0144 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0144 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Xử lý biên phân trang khi API trả totalCount=0 và items=[] [UI-TIPS-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Xử lý biên phân trang khi API trả totalCount=0 và items=[]. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Xử lý biên phân trang khi API trả totalCount=0 và items=[] (totalCount=0, items=[]).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=0, items=[]; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 145. UI-TIPS-0145 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0145 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } (200 {success:false}).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | 200 {success:false}; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 146. UI-TIPS-0146 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0146 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } (200 {success:false}).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | 200 {success:false}; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 147. UI-TIPS-0147 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0147 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } (200 {success:false}).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | 200 {success:false}; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 148. UI-TIPS-0148 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0148 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } (200 {success:false}).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | 200 {success:false}; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 149. UI-TIPS-0149 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0149 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } (200 {success:false}).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | 200 {success:false}; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 150. UI-TIPS-0150 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0150 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } [UI-TIPS-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Xử lý an toàn khi API trả HTTP 200 nhưng { success: false, message: 'Catalog busy' } (200 {success:false}).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | 200 {success:false}; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 151. UI-TIPS-0151 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0151 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) (totalCount=13, pageSize=12).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=13, pageSize=12; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 152. UI-TIPS-0152 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0152 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) (totalCount=13, pageSize=12).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=13, pageSize=12; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 153. UI-TIPS-0153 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0153 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) (totalCount=13, pageSize=12).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=13, pageSize=12; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 154. UI-TIPS-0154 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0154 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) (totalCount=13, pageSize=12).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=13, pageSize=12; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 155. UI-TIPS-0155 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0155 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) (totalCount=13, pageSize=12).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=13, pageSize=12; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 156. UI-TIPS-0156 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0156 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) [UI-TIPS-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Phân trang chính xác ở biên 13 bản ghi (Trang 1 đủ 12 thẻ, Trang 2 đúng 1 thẻ) (totalCount=13, pageSize=12).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | totalCount=13, pageSize=12; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 157. UI-TIPS-0157 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0157 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none (Inspect raw DOM tree của thẻ & modal Tip).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Inspect raw DOM tree của thẻ & modal Tip; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 158. UI-TIPS-0158 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0158 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none (Inspect raw DOM tree của thẻ & modal Tip).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Inspect raw DOM tree của thẻ & modal Tip; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 159. UI-TIPS-0159 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0159 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none (Inspect raw DOM tree của thẻ & modal Tip).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Inspect raw DOM tree của thẻ & modal Tip; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 160. UI-TIPS-0160 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0160 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none (Inspect raw DOM tree của thẻ & modal Tip).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Inspect raw DOM tree của thẻ & modal Tip; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 161. UI-TIPS-0161 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0161 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none (Inspect raw DOM tree của thẻ & modal Tip).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Inspect raw DOM tree của thẻ & modal Tip; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 162. UI-TIPS-0162 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0162 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none [UI-TIPS-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Kiểm toán bảo mật DOM: không chôn 70% văn bản Paid còn lại trong phần tử CSS display:none (Inspect raw DOM tree của thẻ & modal Tip).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Inspect raw DOM tree của thẻ & modal Tip; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 163. UI-TIPS-0163 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0163 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape (AtelierDropdown interaction).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | AtelierDropdown interaction; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 164. UI-TIPS-0164 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0164 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape (AtelierDropdown interaction).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | AtelierDropdown interaction; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 165. UI-TIPS-0165 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0165 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape (AtelierDropdown interaction).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | AtelierDropdown interaction; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 166. UI-TIPS-0166 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0166 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape (AtelierDropdown interaction).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | AtelierDropdown interaction; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 167. UI-TIPS-0167 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0167 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape (AtelierDropdown interaction).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | AtelierDropdown interaction; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 168. UI-TIPS-0168 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0168 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape [UI-TIPS-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Vận hành dropdown lọc AtelierDropdown bằng cả chuột và phím mũi tên / Escape (AtelierDropdown interaction).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | AtelierDropdown interaction; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 169. UI-TIPS-0169 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0169 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 (categories 500 + tips 200).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | categories 500 + tips 200; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 170. UI-TIPS-0170 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0170 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 (categories 500 + tips 200).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | categories 500 + tips 200; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 171. UI-TIPS-0171 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0171 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 (categories 500 + tips 200).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | categories 500 + tips 200; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 172. UI-TIPS-0172 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0172 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 (categories 500 + tips 200).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | categories 500 + tips 200; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 173. UI-TIPS-0173 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0173 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 (categories 500 + tips 200).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | categories 500 + tips 200; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 174. UI-TIPS-0174 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0174 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 [UI-TIPS-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Độc lập lỗi: GET /api/categories trả 500 nhưng GET /api/tips trả 200 (categories 500 + tips 200).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | categories 500 + tips 200; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 175. UI-TIPS-0175 — /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0175 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)': Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Miễn phí (isFree=true)' (actor=Guest; dataset=Free tips; response=PagedResult).<br>2. Thực hiện thao tác biên: Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests (Unmount /tips while request in-flight).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Unmount /tips while request in-flight; actor=Guest; dataset=Free tips; response=PagedResult |
| 8 | **Kết quả mong đợi** | Gửi includePreviews=true; các mẹo Free mở đọc 100% không hiện gate khóa, không rò rỉ lỗi console. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 176. UI-TIPS-0176 — /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0176 |
| 3 | **Tên kiểm thử** | /tips biên [Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)': Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Guest trên tập dữ liệu Mẹo Trả phí (isFree=false, chế độ 30% Preview)' (actor=Guest; dataset=Paid preview tips; isContentTruncated=true).<br>2. Thực hiện thao tác biên: Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests (Unmount /tips while request in-flight).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Unmount /tips while request in-flight; actor=Guest; dataset=Paid preview tips; isContentTruncated=true |
| 8 | **Kết quả mong đợi** | Chỉ hiển thị đúng 30% phần mở đầu kèm PreviewGateCard; 70% bí quyết còn lại hoàn toàn không tồn tại trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 177. UI-TIPS-0177 — /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0177 |
| 3 | **Tên kiểm thử** | /tips biên [Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)': Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member còn hạn (Active) trên tập dữ liệu Mẹo Trả phí (100% Full Access)' (actor=Member active; dataset=Paid full tips; Authorization=Bearer).<br>2. Thực hiện thao tác biên: Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests (Unmount /tips while request in-flight).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Unmount /tips while request in-flight; actor=Member active; dataset=Paid full tips; Authorization=Bearer |
| 8 | **Kết quả mong đợi** | Không gửi includePreviews; mở khóa toàn văn 100% mẹo trả phí mà không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 178. UI-TIPS-0178 — /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0178 |
| 3 | **Tên kiểm thử** | /tips biên [Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview': Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Member hết hạn (Expired) khi server hạ quyền Mẹo Trả phí về Preview' (actor=Member expired; dataset=Paid downgraded to preview).<br>2. Thực hiện thao tác biên: Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests (Unmount /tips while request in-flight).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Unmount /tips while request in-flight; actor=Member expired; dataset=Paid downgraded to preview |
| 8 | **Kết quả mong đợi** | Bảo vệ chặt nội dung trả phí tương tự cổng khóa hội viên và dẫn hướng người dùng gia hạn gói. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 179. UI-TIPS-0179 — /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0179 |
| 3 | **Tên kiểm thử** | /tips biên [Định dạng phản hồi Legacy Array phẳng (data: TipDto[])] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])': Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Định dạng phản hồi Legacy Array phẳng (data: TipDto[])' (actor=Guest; responseShape=flat Array[]).<br>2. Thực hiện thao tác biên: Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests (Unmount /tips while request in-flight).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Unmount /tips while request in-flight; actor=Guest; responseShape=flat Array[] |
| 8 | **Kết quả mong đợi** | Nhánh Array.isArray(data) trong RecipesPage.jsx L155 tính đúng total=data.length và kẹp trang an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |

### 180. UI-TIPS-0180 — /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | UI-TIPS-0180 |
| 3 | **Tên kiểm thử** | /tips biên [Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)] — Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests [UI-TIPS-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm thử tình huống biên trên /tips trong nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)': Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo nhánh 'Khung nhìn Mobile 360x800 dưới mạng chậm 3G (kiểm tra Abort & Layout)' (actor=Member active; viewport=360x800; network=Slow3G).<br>2. Thực hiện thao tác biên: Dọn dẹp AbortController & cờ isMounted khi chuyển nhanh từ /tips sang /contests (Unmount /tips while request in-flight).<br>3. Đối chiếu network, state phân trang/modal và DOM. |
| 7 | **Dữ liệu để kiểm thử** | Unmount /tips while request in-flight; actor=Member active; viewport=360x800; network=Slow3G |
| 8 | **Kết quả mong đợi** | Skeleton giữ khung không tràn ngang 360px, AbortController hủy gọn request trễ và tránh setState sau unmount. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx (initialTab='tips'), contentPreview.js, tipApi. |
